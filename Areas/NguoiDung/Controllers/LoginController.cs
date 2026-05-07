using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class LoginController : NguoiDungControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? returnUrl = null)
        {
            if (await GetCurrentCustomerAsync() != null)
            {
                return RedirectAfterLogin(returnUrl);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(string email, string matKhau, bool ghiNho = false, string? returnUrl = null)
        {
            var db = Db;
            if (db == null)
            {
                TempData["NguoiDungToast"] = "Chưa cấu hình DataContext cho hệ thống.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                TempData["NguoiDungToast"] = "Vui lòng nhập email và mật khẩu.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var taiKhoan = await db.TaiKhoans
                .Include(item => item.VaiTro)
                .FirstOrDefaultAsync(item =>
                    item.Email == normalizedEmail &&
                    item.DangHoatDong);

            if (taiKhoan == null ||
                taiKhoan.VaiTro == null ||
                taiKhoan.VaiTro.TenVaiTro != "KHACH_HANG" ||
                !VerifyPassword(matKhau, taiKhoan.MatKhauMaHoa))
            {
                TempData["NguoiDungToast"] = "Email hoặc mật khẩu không đúng.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            await GetOrCreateCartAsync(db, taiKhoan.MaTaiKhoan);
            SignInNguoiDung(taiKhoan, ghiNho);
            TempData["NguoiDungToast"] = "Đăng nhập thành công.";
            return RedirectAfterLogin(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            SignOutNguoiDung();
            TempData["NguoiDungToast"] = "Đã đăng xuất.";
            return RedirectToAction("Index", "Login", new { area = "NguoiDung" });
        }
    }
}
