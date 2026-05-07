using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class RegisterController : NguoiDungControllerBase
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
        public async Task<IActionResult> Create(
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
                TempData["NguoiDungToast"] = "Chưa cấu hình DataContext cho hệ thống.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Index");
            }

            if (string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(matKhau) ||
                matKhau.Length < 6 ||
                matKhau != xacNhanMatKhau)
            {
                TempData["NguoiDungToast"] = "Vui lòng kiểm tra lại thông tin đăng ký.";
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
                TempData["NguoiDungToast"] = "Email đã được sử dụng.";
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
                    TempData["NguoiDungToast"] = "Số điện thoại đã được sử dụng.";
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

            await GetOrCreateCartAsync(db, taiKhoan.MaTaiKhoan);
            SignInNguoiDung(taiKhoan, remember: true);
            TempData["NguoiDungToast"] = "Tạo tài khoản thành công.";
            return RedirectAfterLogin(returnUrl);
        }
    }
}
