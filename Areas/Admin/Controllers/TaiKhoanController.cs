using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TaiKhoanController : AdminControllerBase
    {
        public async Task<IActionResult> Index(string? vaiTro = null, string? keyword = null)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/TaiKhoan");
            }

            var db = Db;
            if (db != null)
            {
                var query = db.TaiKhoans
                    .AsNoTracking()
                    .Include(item => item.VaiTro)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(vaiTro))
                {
                    query = query.Where(item => item.VaiTro != null && item.VaiTro.TenVaiTro == vaiTro);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var key = keyword.Trim();
                    query = query.Where(item =>
                        item.HoTen.Contains(key) ||
                        item.Email.Contains(key) ||
                        (item.SoDienThoai != null && item.SoDienThoai.Contains(key)));
                }

                ViewBag.TaiKhoans = await query.OrderByDescending(item => item.NgayTao).Take(150).ToListAsync();
                ViewBag.VaiTros = await db.VaiTros.AsNoTracking().OrderBy(item => item.TenVaiTro).ToListAsync();
                ViewBag.VaiTro = vaiTro;
                ViewBag.Keyword = keyword;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapTaiKhoanNhanVien(
            string hoTen,
            string email,
            string matKhau,
            string vaiTro,
            string? soDienThoai = null)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/TaiKhoan");
            }

            var db = Db;
            if (db == null)
            {
                TempData["AdminToast"] = "Chưa cấu hình DataContext.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(hoTen) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(matKhau) ||
                matKhau.Length < 6)
            {
                TempData["AdminToast"] = "Vui lòng nhập đủ họ tên, email, số điện thoại và mật khẩu từ 6 ký tự.";
                return RedirectToAction("Index");
            }

            var roleCode = ChuanHoaVaiTroNhanVien(vaiTro);
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var normalizedPhone = soDienThoai.Trim();

            var emailExists = await db.TaiKhoans
                .AsNoTracking()
                .AnyAsync(item => item.Email == normalizedEmail);
            if (emailExists)
            {
                TempData["AdminToast"] = "Email đã được tài khoản khác sử dụng.";
                return RedirectToAction("Index");
            }

            var phoneExists = await db.TaiKhoans
                .AsNoTracking()
                .AnyAsync(item => item.SoDienThoai == normalizedPhone);
            if (phoneExists)
            {
                TempData["AdminToast"] = "Số điện thoại đã được tài khoản khác sử dụng.";
                return RedirectToAction("Index");
            }

            var role = await db.VaiTros.FirstOrDefaultAsync(item => item.TenVaiTro == roleCode);
            if (role == null)
            {
                role = new VaiTro
                {
                    TenVaiTro = roleCode,
                    MoTa = roleCode == "SHIPPER" ? "Nhân viên giao hàng" : "Nhân viên bán hàng",
                    NgayTao = DateTime.Now
                };
                db.VaiTros.Add(role);
                await db.SaveChangesAsync();
            }

            db.TaiKhoans.Add(new TaiKhoan
            {
                MaVaiTro = role.MaVaiTro,
                HoTen = hoTen.Trim(),
                Email = normalizedEmail,
                SoDienThoai = normalizedPhone,
                MatKhauMaHoa = NormalizePassword(matKhau),
                DangHoatDong = true,
                NgayTao = DateTime.Now
            });

            await db.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cấp tài khoản nhân viên.";
            return RedirectToAction("Index", new { vaiTro = roleCode });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(long maTaiKhoan, bool dangHoatDong)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/TaiKhoan");
            }

            var db = Db;
            var taiKhoan = db == null ? null : await db.TaiKhoans.FirstOrDefaultAsync(item => item.MaTaiKhoan == maTaiKhoan);
            if (taiKhoan == null)
            {
                return NotFound();
            }

            taiKhoan.DangHoatDong = dangHoatDong;
            taiKhoan.NgayCapNhat = DateTime.Now;
            await db!.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật tài khoản.";
            return RedirectToAction("Index");
        }

        private static string ChuanHoaVaiTroNhanVien(string? value)
        {
            return string.Equals(value, "SHIPPER", StringComparison.OrdinalIgnoreCase)
                ? "SHIPPER"
                : "NHAN_VIEN";
        }
    }
}
