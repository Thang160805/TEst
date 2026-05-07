using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class LoginController : NhanVienControllerBase
    {
        public async Task<IActionResult> Index(string? returnUrl = null)
        {
            if (await GetCurrentStaffAsync() != null)
            {
                return RedirectToAction("Index", "Dashboard", new { area = "NhanVien" });
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string email, string matKhau, bool remember = false, string? returnUrl = null)
        {
            var db = Db;
            if (db == null)
            {
                TempData["NhanVienToast"] = "Chưa cấu hình DataContext.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                TempData["NhanVienToast"] = "Vui lòng nhập email và mật khẩu.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var taiKhoan = await db.TaiKhoans
                .Include(item => item.VaiTro)
                .FirstOrDefaultAsync(item =>
                    item.Email == normalizedEmail &&
                    item.DangHoatDong &&
                    item.VaiTro != null &&
                    (item.VaiTro.TenVaiTro == "NHAN_VIEN" ||
                     item.VaiTro.TenVaiTro == "SHIPPER"));

            if (taiKhoan == null || !VerifyPassword(matKhau, taiKhoan.MatKhauMaHoa))
            {
                TempData["NhanVienToast"] = "Email hoặc mật khẩu nhân viên không đúng.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            SignInNhanVien(taiKhoan, remember);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Dashboard", new { area = "NhanVien" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            SignOutNhanVien();
            TempData["NhanVienToast"] = "Đã đăng xuất khỏi khu vực nhân viên.";
            return RedirectToAction("Index", "Login", new { area = "NhanVien" });
        }
    }
}
