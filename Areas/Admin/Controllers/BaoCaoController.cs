using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BaoCaoController : AdminControllerBase
    {
        public async Task<IActionResult> Index(string range = "month")
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/BaoCao");
            }

            var db = Db;
            if (db != null)
            {
                var today = DateTime.Today;
                var from = range switch
                {
                    "today" => today,
                    "week" => today.AddDays(-6),
                    _ => new DateTime(today.Year, today.Month, 1)
                };
                var to = today.AddDays(1);

                var donHangs = await db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Include(item => item.ChiTietDonHangs)
                    .Where(item => item.NgayTao >= from && item.NgayTao < to)
                    .ToListAsync();

                var donHopLe = donHangs
                    .Where(item => item.TrangThaiDonHang?.MaTrangThaiCode != "DA_HUY")
                    .ToList();

                var doanhThu = donHopLe.Sum(TongDonHang);
                ViewBag.Range = range;
                ViewBag.DoanhThu = doanhThu;
                ViewBag.SoDon = donHopLe.Count;
                ViewBag.GiaTriTrungBinh = donHopLe.Count == 0 ? 0m : doanhThu / donHopLe.Count;
                ViewBag.TopSanPhams = donHopLe
                    .SelectMany(item => item.ChiTietDonHangs)
                    .GroupBy(item => item.TenSanPham)
                    .Select(group => Tuple.Create(
                        group.Key,
                        group.Sum(item => item.SoLuong),
                        group.Sum(item => (item.DonGia + item.TongTienTopping) * item.SoLuong)))
                    .OrderByDescending(item => item.Item2)
                    .Take(10)
                    .ToList();
                ViewBag.DoanhThuTheoNgay = donHopLe
                    .GroupBy(item => item.NgayTao.Date)
                    .Select(group => Tuple.Create(group.Key, group.Sum(TongDonHang), group.Count()))
                    .OrderBy(item => item.Item1)
                    .ToList();
            }

            return View();
        }
    }
}
