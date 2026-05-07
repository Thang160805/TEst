using DACN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DACN.Areas.NguoiDung.Controllers
{
    public abstract class NguoiDungControllerBase : Controller
    {
        protected const string AuthCookieName = "ImWebBuildNguoiDung";
        protected const string CustomerIdCookieName = "ImWebBuildNguoiDungId";
        private const string RootCustomerIdCookieName = "ImWebBuildKhachHangId";
        private const string RootCustomerNameCookieName = "ImWebBuildKhachHangName";
        private const string CustomerIdSessionKey = "KhachHang:Id";
        private const string CustomerNameSessionKey = "KhachHang:Name";
        private const string CustomerEmailSessionKey = "KhachHang:Email";

        protected DataContext? Db => HttpContext.RequestServices.GetService<DataContext>();

        protected bool IsNguoiDungSignedIn =>
            CurrentCustomerId.HasValue || !string.IsNullOrWhiteSpace(CurrentCustomerEmail);

        protected long? CurrentCustomerId
        {
            get
            {
                var rawSessionId = HttpContext.Session.GetString(CustomerIdSessionKey);
                if (long.TryParse(rawSessionId, out var sessionId))
                {
                    return sessionId;
                }

                if ((Request.Cookies.TryGetValue(CustomerIdCookieName, out var rawId) ||
                     Request.Cookies.TryGetValue(RootCustomerIdCookieName, out rawId)) &&
                    long.TryParse(rawId, out var id))
                {
                    return id;
                }

                return null;
            }
        }

        protected string? CurrentCustomerEmail
        {
            get
            {
                var sessionEmail = HttpContext.Session.GetString(CustomerEmailSessionKey);
                if (!string.IsNullOrWhiteSpace(sessionEmail))
                {
                    return sessionEmail.Trim().ToLowerInvariant();
                }

                if (!Request.Cookies.TryGetValue(AuthCookieName, out var rawUser))
                {
                    return null;
                }

                try
                {
                    var decoded = Uri.UnescapeDataString(rawUser);
                    var parts = decoded.Split('|', 2);
                    return parts.Length > 1 ? parts[1].Trim().ToLowerInvariant() : null;
                }
                catch
                {
                    return null;
                }
            }
        }

        protected async Task<TaiKhoan?> GetCurrentCustomerAsync()
        {
            var db = Db;
            if (db == null)
            {
                return null;
            }

            var customerId = CurrentCustomerId;
            if (customerId.HasValue)
            {
                return await db.TaiKhoans
                    .AsNoTracking()
                    .Include(taiKhoan => taiKhoan.VaiTro)
                    .FirstOrDefaultAsync(taiKhoan =>
                        taiKhoan.MaTaiKhoan == customerId.Value &&
                        taiKhoan.DangHoatDong &&
                        taiKhoan.VaiTro != null &&
                        taiKhoan.VaiTro.TenVaiTro == "KHACH_HANG");
            }

            var email = CurrentCustomerEmail;
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return await db.TaiKhoans
                .AsNoTracking()
                .Include(taiKhoan => taiKhoan.VaiTro)
                .FirstOrDefaultAsync(taiKhoan =>
                    taiKhoan.Email == email &&
                    taiKhoan.DangHoatDong &&
                    taiKhoan.VaiTro != null &&
                    taiKhoan.VaiTro.TenVaiTro == "KHACH_HANG");
        }

        protected async Task<int> GetCartQuantityAsync()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null || customer == null)
            {
                return 0;
            }

            return await db.ChiTietGioHangs
                .AsNoTracking()
                .Where(chiTiet => chiTiet.GioHang != null && chiTiet.GioHang.MaTaiKhoan == customer.MaTaiKhoan)
                .SumAsync(chiTiet => (int?)chiTiet.SoLuong) ?? 0;
        }

        protected void SignInNguoiDung(TaiKhoan taiKhoan, bool remember)
        {
            var options = new CookieOptions
            {
                SameSite = SameSiteMode.Lax,
                Secure = Request.IsHttps,
                HttpOnly = true
            };

            if (remember)
            {
                options.Expires = DateTimeOffset.UtcNow.AddDays(14);
            }

            HttpContext.Session.SetString(CustomerIdSessionKey, taiKhoan.MaTaiKhoan.ToString());
            HttpContext.Session.SetString(CustomerNameSessionKey, taiKhoan.HoTen.Trim());
            HttpContext.Session.SetString(CustomerEmailSessionKey, taiKhoan.Email.Trim().ToLowerInvariant());

            var value = Uri.EscapeDataString($"{taiKhoan.HoTen.Trim()}|{taiKhoan.Email.Trim().ToLowerInvariant()}");
            Response.Cookies.Append(AuthCookieName, value, options);
            Response.Cookies.Append(CustomerIdCookieName, taiKhoan.MaTaiKhoan.ToString(), options);
            Response.Cookies.Append(RootCustomerIdCookieName, taiKhoan.MaTaiKhoan.ToString(), options);
            Response.Cookies.Append(RootCustomerNameCookieName, Uri.EscapeDataString(taiKhoan.HoTen.Trim()), options);
        }

        protected void SignOutNguoiDung()
        {
            HttpContext.Session.Remove(CustomerIdSessionKey);
            HttpContext.Session.Remove(CustomerNameSessionKey);
            HttpContext.Session.Remove(CustomerEmailSessionKey);
            Response.Cookies.Delete(AuthCookieName);
            Response.Cookies.Delete(CustomerIdCookieName);
            Response.Cookies.Delete(RootCustomerIdCookieName);
            Response.Cookies.Delete(RootCustomerNameCookieName);
        }

        protected IActionResult RedirectToLogin(string returnUrl)
        {
            TempData["NguoiDungToast"] = "Vui lòng đăng nhập để tiếp tục.";
            return RedirectToAction("Index", "Login", new { area = "NguoiDung", returnUrl });
        }

        protected IActionResult RedirectAfterLogin(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home", new { area = "NguoiDung" });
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

        protected async Task<GioHang> GetOrCreateCartAsync(DataContext db, long customerId)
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

        protected static decimal TinhThanhTienGioHang(ChiTietGioHang chiTiet)
        {
            var tienTopping = chiTiet.ChiTietGioHangToppings
                .Sum(topping => topping.DonGia * topping.SoLuong);
            return (chiTiet.DonGia + tienTopping) * chiTiet.SoLuong;
        }
    }
}
