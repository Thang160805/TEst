using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class GioiThieuController : CustomerControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            if (db != null)
            {
                ViewBag.SoSanPham = await db.SanPhams
                    .AsNoTracking()
                    .CountAsync(sanPham => sanPham.ConBan);

                ViewBag.SoDonHang = await db.DonHangs
                    .AsNoTracking()
                    .CountAsync();

                ViewBag.DiemDanhGia = await db.DanhGias
                    .AsNoTracking()
                    .Where(danhGia => danhGia.DangHienThi)
                    .Select(danhGia => (double?)danhGia.SoSao)
                    .AverageAsync() ?? 0;

                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            }

            return View();
        }
    }
}
