using DACN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DACN.Areas.NhanVien.Controllers
{
    public abstract class NhanVienControllerBase : Controller
    {
        protected const string StaffCookieName = "ImWebBuildNhanVien";
        protected const string StaffIdCookieName = "ImWebBuildNhanVienId";
        private const string StaffIdSessionKey = "NhanVien:Id";
        private const string StaffNameSessionKey = "NhanVien:Name";
        private const string StaffEmailSessionKey = "NhanVien:Email";

        protected DataContext? Db => HttpContext.RequestServices.GetService<DataContext>();

        protected long? CurrentStaffId
        {
            get
            {
                var rawSessionId = HttpContext.Session.GetString(StaffIdSessionKey);
                if (long.TryParse(rawSessionId, out var sessionId))
                {
                    return sessionId;
                }

                if (Request.Cookies.TryGetValue(StaffIdCookieName, out var rawId) &&
                    long.TryParse(rawId, out var id))
                {
                    return id;
                }

                return null;
            }
        }

        protected string? CurrentStaffEmail
        {
            get
            {
                var sessionEmail = HttpContext.Session.GetString(StaffEmailSessionKey);
                if (!string.IsNullOrWhiteSpace(sessionEmail))
                {
                    return sessionEmail.Trim().ToLowerInvariant();
                }

                if (!Request.Cookies.TryGetValue(StaffCookieName, out var rawUser))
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

        protected async Task<TaiKhoan?> GetCurrentStaffAsync()
        {
            var db = Db;
            if (db == null)
            {
                return null;
            }

            var staffId = CurrentStaffId;
            if (staffId.HasValue)
            {
                return await db.TaiKhoans
                    .AsNoTracking()
                    .Include(taiKhoan => taiKhoan.VaiTro)
                    .FirstOrDefaultAsync(taiKhoan =>
                        taiKhoan.MaTaiKhoan == staffId.Value &&
                        taiKhoan.DangHoatDong &&
                        taiKhoan.VaiTro != null &&
                        (taiKhoan.VaiTro.TenVaiTro == "NHAN_VIEN" ||
                         taiKhoan.VaiTro.TenVaiTro == "SHIPPER"));
            }

            var email = CurrentStaffEmail;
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
                    (taiKhoan.VaiTro.TenVaiTro == "NHAN_VIEN" ||
                     taiKhoan.VaiTro.TenVaiTro == "SHIPPER"));
        }

        protected async Task<bool> PrepareStaffLayoutAsync()
        {
            var staff = await GetCurrentStaffAsync();
            if (staff == null)
            {
                return false;
            }

            ViewBag.NhanVien = staff;
            return true;
        }

        protected IActionResult RedirectToStaffLogin(string returnUrl)
        {
            TempData["NhanVienToast"] = "Vui lòng đăng nhập tài khoản nhân viên.";
            return RedirectToAction("Index", "Login", new { area = "NhanVien", returnUrl });
        }

        protected void SignInNhanVien(TaiKhoan taiKhoan, bool remember)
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

            HttpContext.Session.SetString(StaffIdSessionKey, taiKhoan.MaTaiKhoan.ToString());
            HttpContext.Session.SetString(StaffNameSessionKey, taiKhoan.HoTen.Trim());
            HttpContext.Session.SetString(StaffEmailSessionKey, taiKhoan.Email.Trim().ToLowerInvariant());

            var value = Uri.EscapeDataString($"{taiKhoan.HoTen.Trim()}|{taiKhoan.Email.Trim().ToLowerInvariant()}");
            Response.Cookies.Append(StaffCookieName, value, options);
            Response.Cookies.Append(StaffIdCookieName, taiKhoan.MaTaiKhoan.ToString(), options);
        }

        protected void SignOutNhanVien()
        {
            HttpContext.Session.Remove(StaffIdSessionKey);
            HttpContext.Session.Remove(StaffNameSessionKey);
            HttpContext.Session.Remove(StaffEmailSessionKey);
            Response.Cookies.Delete(StaffCookieName);
            Response.Cookies.Delete(StaffIdCookieName);
        }

        protected static string NormalizePassword(string password) => password.Trim();

        protected static bool VerifyPassword(string inputPassword, string storedPassword)
        {
            return string.Equals(storedPassword, NormalizePassword(inputPassword), StringComparison.Ordinal);
        }

        protected static decimal TinhTongDonHang(DonHang donHang)
        {
            return donHang.TongTienHang - donHang.TienGiamGia + donHang.PhiGiaoHang;
        }

        protected static string TenTrangThai(string code)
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

        protected static string ChuanHoaTrangThai(string value)
        {
            string[] allowed = { "CHO_XAC_NHAN", "DANG_PHA", "DANG_GIAO", "HOAN_THANH", "DA_HUY" };
            return allowed.Contains(value) ? value : "CHO_XAC_NHAN";
        }
    }
}
