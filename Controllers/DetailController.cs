using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class DetailController : CustomerControllerBase
    {
        public async Task<IActionResult> Index(long? id, string? slug)
        {
            var db = Db;
            if (db == null)
            {
                return View();
            }

            var query = db.SanPhams
                .AsNoTracking()
                .Include(sanPham => sanPham.DanhMuc)
                .Include(sanPham => sanPham.SanPhamKichCos)
                    .ThenInclude(item => item.KichCo)
                .Include(sanPham => sanPham.SanPhamToppings)
                    .ThenInclude(item => item.Topping)
                .Where(sanPham => sanPham.ConBan);

            SanPham? sanPham;
            if (id.HasValue)
            {
                sanPham = await query.FirstOrDefaultAsync(item => item.MaSanPham == id.Value);
            }
            else if (!string.IsNullOrWhiteSpace(slug))
            {
                sanPham = await query.FirstOrDefaultAsync(item => item.DuongDan == slug);
            }
            else
            {
                sanPham = await query
                    .OrderByDescending(item => item.LaSanPhamNoiBat)
                    .ThenByDescending(item => item.NgayTao)
                    .FirstOrDefaultAsync();
            }

            if (sanPham == null)
            {
                TempData["Toast"] = "Chưa tìm thấy sản phẩm phù hợp trong cơ sở dữ liệu.";
                return View();
            }

            var sanPhamLienQuan = await db.SanPhams
                .AsNoTracking()
                .Include(item => item.DanhMuc)
                .Where(item =>
                    item.ConBan &&
                    item.MaSanPham != sanPham.MaSanPham &&
                    item.MaDanhMuc == sanPham.MaDanhMuc)
                .OrderByDescending(item => item.LaSanPhamNoiBat)
                .ThenByDescending(item => item.NgayTao)
                .Take(4)
                .ToListAsync();

            var danhGias = await db.DanhGias
                .AsNoTracking()
                .Include(danhGia => danhGia.TaiKhoan)
                .Where(danhGia => danhGia.MaSanPham == sanPham.MaSanPham && danhGia.DangHienThi)
                .OrderByDescending(danhGia => danhGia.NgayTao)
                .Take(8)
                .ToListAsync();

            ViewBag.SanPham = sanPham;
            ViewBag.SanPhamLienQuan = sanPhamLienQuan;
            ViewBag.DanhGias = danhGias;
            ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            return View(sanPham);
        }
    }
}
