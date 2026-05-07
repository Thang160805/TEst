using System.Diagnostics;
using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class HomeController : CustomerControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            if (db != null)
            {
                var danhMucs = await db.DanhMucs
                    .AsNoTracking()
                    .Where(danhMuc => danhMuc.DangHoatDong)
                    .OrderBy(danhMuc => danhMuc.ThuTuHienThi)
                    .ThenBy(danhMuc => danhMuc.TenDanhMuc)
                    .Take(8)
                    .ToListAsync();

                var sanPhamNoiBat = await db.SanPhams
                    .AsNoTracking()
                    .Include(sanPham => sanPham.DanhMuc)
                    .Include(sanPham => sanPham.SanPhamKichCos)
                        .ThenInclude(item => item.KichCo)
                    .Where(sanPham => sanPham.ConBan && sanPham.LaSanPhamNoiBat)
                    .OrderByDescending(sanPham => sanPham.NgayTao)
                    .Take(8)
                    .ToListAsync();

                if (!sanPhamNoiBat.Any())
                {
                    sanPhamNoiBat = await db.SanPhams
                        .AsNoTracking()
                        .Include(sanPham => sanPham.DanhMuc)
                        .Include(sanPham => sanPham.SanPhamKichCos)
                            .ThenInclude(item => item.KichCo)
                        .Where(sanPham => sanPham.ConBan)
                        .OrderByDescending(sanPham => sanPham.NgayTao)
                        .Take(8)
                        .ToListAsync();
                }

                var now = DateTime.Now;
                var maGiamGias = await db.MaGiamGias
                    .AsNoTracking()
                    .Where(ma =>
                        ma.DangHoatDong &&
                        ma.NgayBatDau <= now &&
                        ma.NgayKetThuc >= now &&
                        (ma.GioiHanSuDung == null || ma.SoLanDaDung < ma.GioiHanSuDung))
                    .OrderBy(ma => ma.NgayKetThuc)
                    .Take(4)
                    .ToListAsync();

                ViewBag.DanhMucs = danhMucs;
                ViewBag.SanPhamNoiBat = sanPhamNoiBat;
                ViewBag.MaGiamGias = maGiamGias;
                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
