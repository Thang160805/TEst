using DACN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DACN.Areas.Admin.Controllers
{
    public abstract class AdminControllerBase : Controller
    {
        protected const string AdminCookieName = "ImWebBuildAdmin";
        protected const string AdminIdCookieName = "ImWebBuildAdminId";
        private const string AdminIdSessionKey = "Admin:Id";
        private const string AdminNameSessionKey = "Admin:Name";
        private const string AdminEmailSessionKey = "Admin:Email";

        protected DataContext? Db => HttpContext.RequestServices.GetService<DataContext>();

        protected long? CurrentAdminId
        {
            get
            {
                var rawSessionId = HttpContext.Session.GetString(AdminIdSessionKey);
                if (long.TryParse(rawSessionId, out var sessionId))
                {
                    return sessionId;
                }

                if (Request.Cookies.TryGetValue(AdminIdCookieName, out var rawId) &&
                    long.TryParse(rawId, out var id))
                {
                    return id;
                }

                return null;
            }
        }

        protected async Task<TaiKhoan?> GetCurrentAdminAsync()
        {
            var db = Db;
            var adminId = CurrentAdminId;
            if (db == null || !adminId.HasValue)
            {
                return null;
            }

            return await db.TaiKhoans
                .AsNoTracking()
                .Include(item => item.VaiTro)
                .FirstOrDefaultAsync(item =>
                    item.MaTaiKhoan == adminId.Value &&
                    item.DangHoatDong &&
                    item.VaiTro != null &&
                    item.VaiTro.TenVaiTro == "ADMIN");
        }

        protected async Task<bool> PrepareAdminLayoutAsync()
        {
            var admin = await GetCurrentAdminAsync();
            if (admin == null)
            {
                return false;
            }

            ViewBag.Admin = admin;
            return true;
        }

        protected IActionResult RedirectToAdminLogin(string returnUrl)
        {
            TempData["AdminToast"] = "Vui lòng đăng nhập tài khoản ADMIN.";
            return RedirectToAction("Index", "Login", new { area = "Admin", returnUrl });
        }

        protected void SignInAdmin(TaiKhoan taiKhoan, bool remember)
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

            HttpContext.Session.SetString(AdminIdSessionKey, taiKhoan.MaTaiKhoan.ToString());
            HttpContext.Session.SetString(AdminNameSessionKey, taiKhoan.HoTen.Trim());
            HttpContext.Session.SetString(AdminEmailSessionKey, taiKhoan.Email.Trim().ToLowerInvariant());

            var value = Uri.EscapeDataString($"{taiKhoan.HoTen.Trim()}|{taiKhoan.Email.Trim().ToLowerInvariant()}");
            Response.Cookies.Append(AdminCookieName, value, options);
            Response.Cookies.Append(AdminIdCookieName, taiKhoan.MaTaiKhoan.ToString(), options);
        }

        protected void SignOutAdmin()
        {
            HttpContext.Session.Remove(AdminIdSessionKey);
            HttpContext.Session.Remove(AdminNameSessionKey);
            HttpContext.Session.Remove(AdminEmailSessionKey);
            Response.Cookies.Delete(AdminCookieName);
            Response.Cookies.Delete(AdminIdCookieName);
        }

        protected static string NormalizePassword(string password) => password.Trim();

        protected static bool VerifyPassword(string inputPassword, string storedPassword)
        {
            return string.Equals(storedPassword, NormalizePassword(inputPassword), StringComparison.Ordinal);
        }

        protected static decimal TongDonHang(DonHang donHang)
        {
            return donHang.TongTienHang - donHang.TienGiamGia + donHang.PhiGiaoHang;
        }

        protected static string TenTrangThaiDonHang(string code)
        {
            return code switch
            {
                "CHO_XAC_NHAN" => "Chờ xác nhận",
                "DANG_PHA" => "Đang pha chế",
                "DANG_GIAO" => "Đang giao",
                "HOAN_THANH" => "Hoàn thành",
                "DA_HUY" => "Đã hủy",
                _ => code
            };
        }

        protected static string ChuanHoaTrangThaiDonHang(string value)
        {
            string[] allowed = { "CHO_XAC_NHAN", "DANG_PHA", "DANG_GIAO", "HOAN_THANH", "DA_HUY" };
            return allowed.Contains(value) ? value : "CHO_XAC_NHAN";
        }
    }
}
