using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class DashboardController : NhanVienControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/Dashboard");
            }

            var db = Db;
            if (db != null)
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var donHangHomNay = await db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Include(item => item.TaiKhoan)
                    .Include(item => item.ChiTietDonHangs)
                    .Where(item => item.NgayTao >= today && item.NgayTao < tomorrow)
                    .ToListAsync();

                var donCanXuLy = await db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Include(item => item.TaiKhoan)
                    .Include(item => item.ChiTietDonHangs)
                    .Where(item =>
                        item.TrangThaiDonHang != null &&
                        item.TrangThaiDonHang.MaTrangThaiCode != "HOAN_THANH" &&
                        item.TrangThaiDonHang.MaTrangThaiCode != "DA_HUY")
                    .OrderBy(item => item.NgayTao)
                    .Take(8)
                    .ToListAsync();

                ViewBag.DonMoiHomNay = donHangHomNay.Count(item => item.TrangThaiDonHang?.MaTrangThaiCode == "CHO_XAC_NHAN");
                ViewBag.MonCanXuLy = donCanXuLy.Sum(item => item.ChiTietDonHangs.Sum(ct => ct.SoLuong));
                ViewBag.DonDangGiao = donHangHomNay.Count(item => item.TrangThaiDonHang?.MaTrangThaiCode == "DANG_GIAO");
                ViewBag.DoanhThuHomNay = donHangHomNay
                    .Where(item => item.TrangThaiDonHang?.MaTrangThaiCode != "DA_HUY")
                    .Sum(TinhTongDonHang);
                ViewBag.DonCanXuLy = donCanXuLy;
            }

            return View();
        }
    }
}
