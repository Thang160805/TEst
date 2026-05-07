using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class HomeController : NguoiDungControllerBase
    {
        public async Task<IActionResult> Index(int? danhMuc, string? keyword)
        {
            var db = Db;
            if (db != null)
            {
                var danhMucs = await db.DanhMucs
                    .AsNoTracking()
                    .Where(item => item.DangHoatDong)
                    .OrderBy(item => item.ThuTuHienThi)
                    .ThenBy(item => item.TenDanhMuc)
                    .ToListAsync();

                var sanPhamQuery = db.SanPhams
                    .AsNoTracking()
                    .Include(item => item.DanhMuc)
                    .Include(item => item.SanPhamKichCos)
                        .ThenInclude(item => item.KichCo)
                    .Where(item => item.ConBan && item.DanhMuc != null && item.DanhMuc.DangHoatDong);

                if (danhMuc.HasValue)
                {
                    sanPhamQuery = sanPhamQuery.Where(item => item.MaDanhMuc == danhMuc.Value);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var normalizedKeyword = keyword.Trim();
                    sanPhamQuery = sanPhamQuery.Where(item =>
                        item.TenSanPham.Contains(normalizedKeyword) ||
                        item.DuongDan.Contains(normalizedKeyword) ||
                        (item.MoTa != null && item.MoTa.Contains(normalizedKeyword)));
                }

                var now = DateTime.Now;
                ViewBag.DanhMucs = danhMucs;
                ViewBag.SanPhams = await sanPhamQuery
                    .OrderByDescending(item => item.LaSanPhamNoiBat)
                    .ThenByDescending(item => item.NgayTao)
                    .Take(12)
                    .ToListAsync();
                ViewBag.MaGiamGias = await db.MaGiamGias
                    .AsNoTracking()
                    .Where(item =>
                        item.DangHoatDong &&
                        item.NgayBatDau <= now &&
                        item.NgayKetThuc >= now &&
                        (item.GioiHanSuDung == null || item.SoLanDaDung < item.GioiHanSuDung))
                    .OrderBy(item => item.NgayKetThuc)
                    .Take(6)
                    .ToListAsync();
                ViewBag.KhachHang = await GetCurrentCustomerAsync();
                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
                ViewBag.DanhMucDangChon = danhMuc;
                ViewBag.Keyword = keyword;
            }

            return View();
        }
    }
}
