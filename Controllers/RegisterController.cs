using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class RegisterController : CustomerControllerBase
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
        public async Task<IActionResult> DangKy(
            string hoTen,
            string email,
            string matKhau,
            string xacNhanMatKhau,
            string? soDienThoai = null,
            string? returnUrl = null)
        {
            var db = Db;
            if (db == null)
            {
                TempData["Toast"] = "Chưa cấu hình DataContext cho hệ thống.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            if (string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(matKhau) ||
                matKhau.Length < 6 ||
                matKhau != xacNhanMatKhau)
            {
                TempData["Toast"] = "Vui lòng kiểm tra lại thông tin đăng ký.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var normalizedPhone = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();
            var emailExists = await db.TaiKhoans
                .AsNoTracking()
                .AnyAsync(item => item.Email == normalizedEmail);

            if (emailExists)
            {
                TempData["Toast"] = "Email đã được sử dụng.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            if (!string.IsNullOrWhiteSpace(normalizedPhone))
            {
                var phoneExists = await db.TaiKhoans
                    .AsNoTracking()
                    .AnyAsync(item => item.SoDienThoai == normalizedPhone);

                if (phoneExists)
                {
                    TempData["Toast"] = "Số điện thoại đã được sử dụng.";
                    ViewBag.ReturnUrl = returnUrl;
                    return View("Index");
                }
            }

            var roleId = await GetOrCreateCustomerRoleIdAsync(db);
            var taiKhoan = new TaiKhoan
            {
                MaVaiTro = roleId,
                HoTen = hoTen.Trim(),
                Email = normalizedEmail,
                SoDienThoai = normalizedPhone,
                MatKhauMaHoa = NormalizePassword(matKhau),
                DangHoatDong = true,
                NgayTao = DateTime.Now
            };

            db.TaiKhoans.Add(taiKhoan);
            await db.SaveChangesAsync();

            await EnsureCustomerCartAsync(db, taiKhoan.MaTaiKhoan);

            SignInCustomer(taiKhoan, remember: true);
            TempData["Toast"] = "Tạo tài khoản thành công.";
            return RedirectToLocal(returnUrl);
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
