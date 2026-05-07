using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DonHangController : AdminControllerBase
    {
        public async Task<IActionResult> Index(string? trangThai = null, string? keyword = null)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/DonHang");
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
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(trangThai))
                {
                    query = query.Where(item => item.TrangThaiDonHang != null && item.TrangThaiDonHang.MaTrangThaiCode == trangThai);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var key = keyword.Trim();
                    query = query.Where(item =>
                        item.MaDonHangCode.Contains(key) ||
                        item.TenNguoiNhan.Contains(key) ||
                        item.SoDienThoaiNhan.Contains(key));
                }

                ViewBag.DonHangs = await query.OrderByDescending(item => item.NgayTao).Take(150).ToListAsync();
                ViewBag.TrangThai = trangThai;
                ViewBag.Keyword = keyword;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(long id, string maTrangThai)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/DonHang");
            }

            var db = Db;
            var admin = ViewBag.Admin as TaiKhoan;
            if (db == null || admin == null)
            {
                return RedirectToAction("Index");
            }

            var donHang = await db.DonHangs
                .Include(item => item.ThanhToan)
                .Include(item => item.GiaoHang)
                .FirstOrDefaultAsync(item => item.MaDonHang == id);

            if (donHang == null)
            {
                return NotFound();
            }

            var code = ChuanHoaTrangThaiDonHang(maTrangThai);
            var status = await GetOrCreateStatusAsync(db, code);
            donHang.MaTrangThai = status.MaTrangThai;
            donHang.NgayCapNhat = DateTime.Now;

            db.LichSuTrangThaiDonHangs.Add(new LichSuTrangThaiDonHang
            {
                MaDonHang = donHang.MaDonHang,
                MaTrangThai = status.MaTrangThai,
                MaTaiKhoanThayDoi = admin.MaTaiKhoan,
                GhiChu = $"Admin cập nhật trạng thái: {status.TenTrangThai}",
                ThoiGianThayDoi = DateTime.Now
            });

            if (code == "DANG_GIAO" && donHang.GiaoHang != null)
            {
                donHang.GiaoHang.TrangThaiGiaoHang = "DANG_GIAO";
            }

            if (code == "HOAN_THANH")
            {
                if (donHang.GiaoHang != null)
                {
                    donHang.GiaoHang.TrangThaiGiaoHang = "DA_GIAO";
                    donHang.GiaoHang.ThoiGianGiaoThanhCong = DateTime.Now;
                }

                if (donHang.ThanhToan != null)
                {
                    donHang.ThanhToan.TrangThaiThanhToan = "DA_THANH_TOAN";
                    donHang.ThanhToan.ThoiGianThanhToan ??= DateTime.Now;
                }
            }

            if (code == "DA_HUY" && donHang.GiaoHang != null)
            {
                donHang.GiaoHang.TrangThaiGiaoHang = "DA_HUY";
            }

            await db.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật đơn hàng.";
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
                TenTrangThai = TenTrangThaiDonHang(code)
            };
            db.TrangThaiDonHangs.Add(status);
            await db.SaveChangesAsync();
            return status;
        }
    }
}
