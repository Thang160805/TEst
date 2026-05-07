using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class TaiKhoanController : NguoiDungControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (customer == null)
            {
                return RedirectToLogin("/NguoiDung/TaiKhoan");
            }

            if (db != null)
            {
                ViewBag.KhachHang = customer;
                ViewBag.DonHangGanDay = await db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Where(item => item.MaTaiKhoan == customer.MaTaiKhoan)
                    .OrderByDescending(item => item.NgayTao)
                    .Take(5)
                    .ToListAsync();
                ViewBag.MaGiamGias = await db.TaiKhoanMaGiamGias
                    .AsNoTracking()
                    .Include(item => item.MaGiamGiaNavigation)
                    .Where(item =>
                        item.MaTaiKhoan == customer.MaTaiKhoan &&
                        !item.DaSuDung &&
                        item.MaGiamGiaNavigation != null &&
                        item.MaGiamGiaNavigation.DangHoatDong &&
                        item.MaGiamGiaNavigation.NgayKetThuc >= DateTime.Now)
                    .OrderBy(item => item.MaGiamGiaNavigation!.NgayKetThuc)
                    .ToListAsync();
                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(
            string hoTen,
            string email,
            string? soDienThoai,
            string? gioiTinh,
            DateTime? ngaySinh)
        {
            var db = Db;
            var currentCustomer = await GetCurrentCustomerAsync();
            if (db == null || currentCustomer == null)
            {
                return RedirectToLogin("/NguoiDung/TaiKhoan");
            }

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email))
            {
                TempData["NguoiDungToast"] = "Vui lòng nhập họ tên và email.";
                return RedirectToAction("Index");
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var emailExists = await db.TaiKhoans
                .AsNoTracking()
                .AnyAsync(item =>
                    item.Email == normalizedEmail &&
                    item.MaTaiKhoan != currentCustomer.MaTaiKhoan);

            if (emailExists)
            {
                TempData["NguoiDungToast"] = "Email đã được tài khoản khác sử dụng.";
                return RedirectToAction("Index");
            }

            var normalizedPhone = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();
            if (!string.IsNullOrWhiteSpace(normalizedPhone))
            {
                var phoneExists = await db.TaiKhoans
                    .AsNoTracking()
                    .AnyAsync(item =>
                        item.SoDienThoai == normalizedPhone &&
                        item.MaTaiKhoan != currentCustomer.MaTaiKhoan);

                if (phoneExists)
                {
                    TempData["NguoiDungToast"] = "Số điện thoại đã được tài khoản khác sử dụng.";
                    return RedirectToAction("Index");
                }
            }

            var taiKhoan = await db.TaiKhoans
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == currentCustomer.MaTaiKhoan);

            if (taiKhoan == null)
            {
                return RedirectToLogin("/NguoiDung/TaiKhoan");
            }

            taiKhoan.HoTen = hoTen.Trim();
            taiKhoan.Email = normalizedEmail;
            taiKhoan.SoDienThoai = normalizedPhone;
            taiKhoan.GioiTinh = ChuanHoaGioiTinh(gioiTinh);
            taiKhoan.NgaySinh = ngaySinh;
            taiKhoan.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            SignInNguoiDung(taiKhoan, remember: true);
            TempData["NguoiDungToast"] = "Đã cập nhật thông tin tài khoản.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            var db = Db;
            var currentCustomer = await GetCurrentCustomerAsync();
            if (db == null || currentCustomer == null)
            {
                return RedirectToLogin("/NguoiDung/TaiKhoan");
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) ||
                matKhauMoi.Length < 6 ||
                matKhauMoi != xacNhanMatKhau)
            {
                TempData["NguoiDungToast"] = "Mật khẩu mới chưa hợp lệ.";
                return RedirectToAction("Index");
            }

            var taiKhoan = await db.TaiKhoans
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == currentCustomer.MaTaiKhoan);

            if (taiKhoan == null || !VerifyPassword(matKhauCu, taiKhoan.MatKhauMaHoa))
            {
                TempData["NguoiDungToast"] = "Mật khẩu hiện tại không đúng.";
                return RedirectToAction("Index");
            }

            taiKhoan.MatKhauMaHoa = NormalizePassword(matKhauMoi);
            taiKhoan.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            TempData["NguoiDungToast"] = "Đã đổi mật khẩu.";
            return RedirectToAction("Index");
        }

        private static string? ChuanHoaGioiTinh(string? gioiTinh)
        {
            if (string.IsNullOrWhiteSpace(gioiTinh))
            {
                return null;
            }

            var value = gioiTinh.Trim();
            return value is "Nam" or "Nữ" or "Khác" ? value : null;
        }
    }
}
