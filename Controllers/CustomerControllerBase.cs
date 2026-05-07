using DACN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DACN.Controllers
{
    public abstract class CustomerControllerBase : Controller
    {
        protected const string CustomerIdCookie = "ImWebBuildKhachHangId";
        protected const string CustomerNameCookie = "ImWebBuildKhachHangName";
        private const string NguoiDungAuthCookie = "ImWebBuildNguoiDung";
        private const string NguoiDungIdCookie = "ImWebBuildNguoiDungId";
        private const string CustomerIdSessionKey = "KhachHang:Id";
        private const string CustomerNameSessionKey = "KhachHang:Name";
        private const string CustomerEmailSessionKey = "KhachHang:Email";

        protected DataContext? Db => HttpContext.RequestServices.GetService<DataContext>();

        protected long? CurrentCustomerId
        {
            get
            {
                var rawSessionId = HttpContext.Session.GetString(CustomerIdSessionKey);
                if (long.TryParse(rawSessionId, out var sessionId))
                {
                    return sessionId;
                }

                if ((Request.Cookies.TryGetValue(CustomerIdCookie, out var rawId) ||
                     Request.Cookies.TryGetValue(NguoiDungIdCookie, out rawId)) &&
                    long.TryParse(rawId, out var id))
                {
                    return id;
                }

                return null;
            }
        }

        protected async Task<TaiKhoan?> GetCurrentCustomerAsync()
        {
            var db = Db;
            var customerId = CurrentCustomerId;
            if (db == null || customerId == null)
            {
                return null;
            }

            return await db.TaiKhoans
                .AsNoTracking()
                .Include(taiKhoan => taiKhoan.VaiTro)
                .FirstOrDefaultAsync(taiKhoan =>
                    taiKhoan.MaTaiKhoan == customerId.Value &&
                    taiKhoan.DangHoatDong &&
                    taiKhoan.VaiTro != null &&
                    taiKhoan.VaiTro.TenVaiTro == "KHACH_HANG");
        }

        protected async Task<int> GetCartQuantityAsync()
        {
            var db = Db;
            var customerId = CurrentCustomerId;
            if (db == null || customerId == null)
            {
                return 0;
            }

            return await db.ChiTietGioHangs
                .AsNoTracking()
                .Where(chiTiet => chiTiet.GioHang != null && chiTiet.GioHang.MaTaiKhoan == customerId.Value)
                .SumAsync(chiTiet => (int?)chiTiet.SoLuong) ?? 0;
        }

        protected void SignInCustomer(TaiKhoan taiKhoan, bool remember)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = Request.IsHttps
            };

            if (remember)
            {
                options.Expires = DateTimeOffset.UtcNow.AddDays(14);
            }

            HttpContext.Session.SetString(CustomerIdSessionKey, taiKhoan.MaTaiKhoan.ToString());
            HttpContext.Session.SetString(CustomerNameSessionKey, taiKhoan.HoTen.Trim());
            HttpContext.Session.SetString(CustomerEmailSessionKey, taiKhoan.Email.Trim().ToLowerInvariant());

            Response.Cookies.Append(CustomerIdCookie, taiKhoan.MaTaiKhoan.ToString(), options);
            Response.Cookies.Append(CustomerNameCookie, Uri.EscapeDataString(taiKhoan.HoTen), options);
            Response.Cookies.Append(NguoiDungIdCookie, taiKhoan.MaTaiKhoan.ToString(), options);
            Response.Cookies.Append(NguoiDungAuthCookie, Uri.EscapeDataString($"{taiKhoan.HoTen.Trim()}|{taiKhoan.Email.Trim().ToLowerInvariant()}"), options);
        }

        protected void SignOutCustomer()
        {
            HttpContext.Session.Remove(CustomerIdSessionKey);
            HttpContext.Session.Remove(CustomerNameSessionKey);
            HttpContext.Session.Remove(CustomerEmailSessionKey);
            Response.Cookies.Delete(CustomerIdCookie);
            Response.Cookies.Delete(CustomerNameCookie);
            Response.Cookies.Delete(NguoiDungIdCookie);
            Response.Cookies.Delete(NguoiDungAuthCookie);
        }

        protected IActionResult RedirectToCustomerLogin(string? returnUrl = null)
        {
            TempData["Toast"] = "Vui lòng đăng nhập để tiếp tục.";
            return RedirectToAction("Index", "Login", new
            {
                returnUrl = string.IsNullOrWhiteSpace(returnUrl)
                    ? $"{Request.Path}{Request.QueryString}"
                    : returnUrl
            });
        }

        protected static string NormalizePassword(string password) => password.Trim();

        protected static bool VerifyPassword(string inputPassword, string storedPassword)
        {
            return string.Equals(storedPassword, NormalizePassword(inputPassword), StringComparison.Ordinal);
        }

        protected async Task<int> GetOrCreateCustomerRoleIdAsync(DataContext db)
        {
            var role = await db.VaiTros
                .FirstOrDefaultAsync(vaiTro => vaiTro.TenVaiTro == "KHACH_HANG");

            if (role != null)
            {
                return role.MaVaiTro;
            }

            role = new VaiTro
            {
                TenVaiTro = "KHACH_HANG",
                MoTa = "Khách hàng mua đồ uống",
                NgayTao = DateTime.Now
            };
            db.VaiTros.Add(role);
            await db.SaveChangesAsync();
            return role.MaVaiTro;
        }

        protected async Task<GioHang> EnsureCustomerCartAsync(DataContext db, long customerId)
        {
            var gioHang = await db.GioHangs
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == customerId);

            if (gioHang != null)
            {
                return gioHang;
            }

            gioHang = new GioHang
            {
                MaTaiKhoan = customerId,
                NgayTao = DateTime.Now
            };
            db.GioHangs.Add(gioHang);
            await db.SaveChangesAsync();
            return gioHang;
        }
    }
}
