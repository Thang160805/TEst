using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class DonHangController : NhanVienControllerBase
    {
        public async Task<IActionResult> Index(string? trangThai = null, string? keyword = null)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/DonHang");
            }

            var db = Db;
            if (db != null)
            {
                var query = db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TaiKhoan)
                    .Include(item => item.TrangThaiDonHang)
                    .Include(item => item.ThanhToan)
                    .Include(item => item.GiaoHang)
                    .Include(item => item.ChiTietDonHangs)
                        .ThenInclude(item => item.ChiTietDonHangToppings)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(trangThai))
                {
                    query = query.Where(item =>
                        item.TrangThaiDonHang != null &&
                        item.TrangThaiDonHang.MaTrangThaiCode == trangThai);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var normalizedKeyword = keyword.Trim();
                    query = query.Where(item =>
                        item.MaDonHangCode.Contains(normalizedKeyword) ||
                        item.TenNguoiNhan.Contains(normalizedKeyword) ||
                        item.SoDienThoaiNhan.Contains(normalizedKeyword) ||
                        (item.EmailNhan != null && item.EmailNhan.Contains(normalizedKeyword)));
                }

                ViewBag.DonHangs = await query
                    .OrderByDescending(item => item.NgayTao)
                    .Take(100)
                    .ToListAsync();
                ViewBag.TrangThai = trangThai;
                ViewBag.Keyword = keyword;
                ViewBag.TrangThais = await db.TrangThaiDonHangs
                    .AsNoTracking()
                    .OrderBy(item => item.MaTrangThai)
                    .ToListAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(long id, string maTrangThai)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/DonHang");
            }

            var db = Db;
            var staff = ViewBag.NhanVien as TaiKhoan;
            if (db == null || staff == null)
            {
                TempData["NhanVienToast"] = "Không thể cập nhật đơn hàng.";
                return RedirectToAction("Index");
            }

            var donHang = await db.DonHangs
                .Include(item => item.TrangThaiDonHang)
                .Include(item => item.ThanhToan)
                .Include(item => item.GiaoHang)
                .FirstOrDefaultAsync(item => item.MaDonHang == id);

            if (donHang == null)
            {
                return NotFound();
            }

            var normalizedStatus = ChuanHoaTrangThai(maTrangThai);
            var trangThai = await GetOrCreateStatusAsync(db, normalizedStatus);

            donHang.MaTrangThai = trangThai.MaTrangThai;
            donHang.NgayCapNhat = DateTime.Now;

            db.LichSuTrangThaiDonHangs.Add(new LichSuTrangThaiDonHang
            {
                MaDonHang = donHang.MaDonHang,
                MaTrangThai = trangThai.MaTrangThai,
                MaTaiKhoanThayDoi = staff.MaTaiKhoan,
                GhiChu = $"Nhân viên cập nhật trạng thái: {trangThai.TenTrangThai}",
                ThoiGianThayDoi = DateTime.Now
            });

            if (normalizedStatus == "DANG_GIAO" && donHang.GiaoHang != null)
            {
                donHang.GiaoHang.TrangThaiGiaoHang = "DANG_GIAO";
            }

            if (normalizedStatus == "HOAN_THANH")
            {
                if (donHang.GiaoHang != null)
                {
                    donHang.GiaoHang.TrangThaiGiaoHang = "DA_GIAO";
                    donHang.GiaoHang.ThoiGianGiaoThanhCong = DateTime.Now;
                }

                if (donHang.ThanhToan != null && donHang.ThanhToan.TrangThaiThanhToan != "DA_THANH_TOAN")
                {
                    donHang.ThanhToan.TrangThaiThanhToan = "DA_THANH_TOAN";
                    donHang.ThanhToan.ThoiGianThanhToan = DateTime.Now;
                }
            }

            if (normalizedStatus == "DA_HUY" && donHang.GiaoHang != null)
            {
                donHang.GiaoHang.TrangThaiGiaoHang = "DA_HUY";
            }

            await db.SaveChangesAsync();
            TempData["NhanVienToast"] = "Đã cập nhật trạng thái đơn hàng.";
            return RedirectToAction("Index");
        }

        private static async Task<TrangThaiDonHang> GetOrCreateStatusAsync(DataContext db, string code)
        {
            var status = await db.TrangThaiDonHangs.FirstOrDefaultAsync(item => item.MaTrangThaiCode == code);
            if (status != null)
            {
                return status;
            }

            status = new TrangThaiDonHang
            {
                MaTrangThaiCode = code,
                TenTrangThai = TenTrangThai(code)
            };
            db.TrangThaiDonHangs.Add(status);
            await db.SaveChangesAsync();
            return status;
        }
    }
}
