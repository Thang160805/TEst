using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class LoginController : CustomerControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Index(string? returnUrl = null)
        {
            if (await GetCurrentCustomerAsync() != null)
            {
                return RedirectToLocal(returnUrl);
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
                TempData["Toast"] = "Chưa cấu hình DataContext cho hệ thống.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                TempData["Toast"] = "Vui lòng nhập email và mật khẩu.";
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
                TempData["Toast"] = "Email hoặc mật khẩu không đúng.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            await EnsureCustomerCartAsync(db, taiKhoan.MaTaiKhoan);
            SignInCustomer(taiKhoan, ghiNho);
            TempData["Toast"] = "Đăng nhập thành công.";
            return RedirectToLocal(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangXuat()
        {
            SignOutCustomer();
            TempData["Toast"] = "Đã đăng xuất.";
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
