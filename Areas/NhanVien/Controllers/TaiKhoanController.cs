using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class TaiKhoanController : NhanVienControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/TaiKhoan");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(string hoTen, string email, string? soDienThoai)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/TaiKhoan");
            }

            var db = Db;
            var staffId = CurrentStaffId;
            if (db == null || !staffId.HasValue)
            {
                TempData["NhanVienToast"] = "Không thể cập nhật tài khoản.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email))
            {
                TempData["NhanVienToast"] = "Vui lòng nhập họ tên và email.";
                return RedirectToAction("Index");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var normalizedPhone = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();
            var emailExists = await db.TaiKhoans
                .AsNoTracking()
                .AnyAsync(item => item.Email == normalizedEmail && item.MaTaiKhoan != staffId.Value);

            if (emailExists)
            {
                TempData["NhanVienToast"] = "Email đã được tài khoản khác sử dụng.";
                return RedirectToAction("Index");
            }

            if (!string.IsNullOrWhiteSpace(normalizedPhone))
            {
                var phoneExists = await db.TaiKhoans
                    .AsNoTracking()
                    .AnyAsync(item => item.SoDienThoai == normalizedPhone && item.MaTaiKhoan != staffId.Value);

                if (phoneExists)
                {
                    TempData["NhanVienToast"] = "Số điện thoại đã được tài khoản khác sử dụng.";
                    return RedirectToAction("Index");
                }
            }

            var taiKhoan = await db.TaiKhoans.FirstOrDefaultAsync(item => item.MaTaiKhoan == staffId.Value);
            if (taiKhoan == null)
            {
                return RedirectToStaffLogin("/NhanVien/TaiKhoan");
            }

            taiKhoan.HoTen = hoTen.Trim();
            taiKhoan.Email = normalizedEmail;
            taiKhoan.SoDienThoai = normalizedPhone;
            taiKhoan.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            SignInNhanVien(taiKhoan, remember: true);
            TempData["NhanVienToast"] = "Đã cập nhật thông tin tài khoản.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/TaiKhoan");
            }

            var db = Db;
            var staffId = CurrentStaffId;
            if (db == null || !staffId.HasValue)
            {
                TempData["NhanVienToast"] = "Không thể đổi mật khẩu.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) ||
                matKhauMoi.Length < 6 ||
                matKhauMoi != xacNhanMatKhau)
            {
                TempData["NhanVienToast"] = "Mật khẩu mới chưa hợp lệ.";
                return RedirectToAction("Index");
            }

            var taiKhoan = await db.TaiKhoans.FirstOrDefaultAsync(item => item.MaTaiKhoan == staffId.Value);
            if (taiKhoan == null || !VerifyPassword(matKhauCu, taiKhoan.MatKhauMaHoa))
            {
                TempData["NhanVienToast"] = "Mật khẩu hiện tại không đúng.";
                return RedirectToAction("Index");
            }

            taiKhoan.MatKhauMaHoa = NormalizePassword(matKhauMoi);
            taiKhoan.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            TempData["NhanVienToast"] = "Đã đổi mật khẩu.";
            return RedirectToAction("Index");
        }
    }
}
