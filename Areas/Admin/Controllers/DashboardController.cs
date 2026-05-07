using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : AdminControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/Dashboard");
            }

            var db = Db;
            if (db != null)
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var donHomNay = await db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Where(item => item.NgayTao >= today && item.NgayTao < tomorrow)
                    .ToListAsync();

                ViewBag.SoDonHomNay = donHomNay.Count;
                ViewBag.DoanhThuHomNay = donHomNay
                    .Where(item => item.TrangThaiDonHang?.MaTrangThaiCode != "DA_HUY")
                    .Sum(TongDonHang);
                ViewBag.SoSanPham = await db.SanPhams.AsNoTracking().CountAsync(item => item.ConBan);
                ViewBag.SoKhachHang = await db.TaiKhoans
                    .AsNoTracking()
                    .CountAsync(item => item.VaiTro != null && item.VaiTro.TenVaiTro == "KHACH_HANG");
                ViewBag.DonMoi = await db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Include(item => item.TaiKhoan)
                    .OrderByDescending(item => item.NgayTao)
                    .Take(8)
                    .ToListAsync();
                ViewBag.TonKhoCanhBao = await db.TonKhoNguyenLieus
                    .AsNoTracking()
                    .Include(item => item.NguyenLieu)
                    .Where(item => item.SoLuongTon <= item.SoLuongToiThieu)
                    .OrderBy(item => item.SoLuongTon)
                    .Take(6)
                    .ToListAsync();
            }

            return View();
        }
    }
}
