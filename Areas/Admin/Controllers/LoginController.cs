using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : AdminControllerBase
    {
        public async Task<IActionResult> Index(string? returnUrl = null)
        {
            if (await GetCurrentAdminAsync() != null)
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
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
                TempData["AdminToast"] = "Chưa cấu hình DataContext.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var normalizedEmail = email?.Trim().ToLowerInvariant() ?? "";
            var taiKhoan = await db.TaiKhoans
                .Include(item => item.VaiTro)
                .FirstOrDefaultAsync(item =>
                    item.Email == normalizedEmail &&
                    item.DangHoatDong &&
                    item.VaiTro != null &&
                    item.VaiTro.TenVaiTro == "ADMIN");

            if (taiKhoan == null || string.IsNullOrWhiteSpace(matKhau) || !VerifyPassword(matKhau, taiKhoan.MatKhauMaHoa))
            {
                TempData["AdminToast"] = "Email hoặc mật khẩu ADMIN không đúng.";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            SignInAdmin(taiKhoan, remember);
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            SignOutAdmin();
            TempData["AdminToast"] = "Đã đăng xuất ADMIN.";
            return RedirectToAction("Index", "Login", new { area = "Admin" });
        }
    }
}
