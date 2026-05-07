using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class BaoCaoController : NhanVienControllerBase
    {
        public async Task<IActionResult> Index(string range = "today")
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/BaoCao");
            }

            var db = Db;
            if (db != null)
            {
                var today = DateTime.Today;
                var from = range switch
                {
                    "week" => today.AddDays(-6),
                    "month" => new DateTime(today.Year, today.Month, 1),
                    _ => today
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

                var soDon = donHopLe.Count;
                var doanhThu = donHopLe.Sum(TinhTongDonHang);
                var soHoanThanh = donHangs.Count(item => item.TrangThaiDonHang?.MaTrangThaiCode == "HOAN_THANH");
                var tiLeHoanThanh = donHangs.Count == 0 ? 0m : Math.Round(soHoanThanh * 100m / donHangs.Count, 1);

                ViewBag.Range = range;
                ViewBag.DoanhThu = doanhThu;
                ViewBag.SoDon = soDon;
                ViewBag.GiaTriTrungBinh = soDon == 0 ? 0m : doanhThu / soDon;
                ViewBag.TiLeHoanThanh = tiLeHoanThanh;
                ViewBag.TuNgay = from;
                ViewBag.DenNgay = to.AddDays(-1);
                ViewBag.TopSanPhams = donHopLe
                    .SelectMany(item => item.ChiTietDonHangs)
                    .GroupBy(item => item.TenSanPham)
                    .Select(group => Tuple.Create(
                        group.Key,
                        group.Sum(item => item.SoLuong),
                        group.Sum(item => (item.DonGia + item.TongTienTopping) * item.SoLuong)))
                    .OrderByDescending(item => item.Item2)
                    .Take(8)
                    .ToList();
                ViewBag.DoanhThuTheoNgay = donHopLe
                    .GroupBy(item => item.NgayTao.Date)
                    .Select(group => Tuple.Create(group.Key, group.Sum(TinhTongDonHang), group.Count()))
                    .OrderBy(item => item.Item1)
                    .ToList();
            }

            return View();
        }
    }
}
