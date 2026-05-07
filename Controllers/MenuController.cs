using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class MenuController : CustomerControllerBase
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

                var query = db.SanPhams
                    .AsNoTracking()
                    .Include(sanPham => sanPham.DanhMuc)
                    .Include(sanPham => sanPham.SanPhamKichCos)
                        .ThenInclude(item => item.KichCo)
                    .Include(sanPham => sanPham.SanPhamToppings)
                        .ThenInclude(item => item.Topping)
                    .Where(sanPham => sanPham.ConBan && sanPham.DanhMuc != null && sanPham.DanhMuc.DangHoatDong);

                if (danhMuc.HasValue)
                {
                    query = query.Where(sanPham => sanPham.MaDanhMuc == danhMuc.Value);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var normalizedKeyword = keyword.Trim();
                    query = query.Where(sanPham =>
                        sanPham.TenSanPham.Contains(normalizedKeyword) ||
                        sanPham.DuongDan.Contains(normalizedKeyword) ||
                        (sanPham.MoTa != null && sanPham.MoTa.Contains(normalizedKeyword)));
                }

                ViewBag.DanhMucs = danhMucs;
                ViewBag.SanPhams = await query
                    .OrderByDescending(sanPham => sanPham.LaSanPhamNoiBat)
                    .ThenByDescending(sanPham => sanPham.NgayTao)
                    .ToListAsync();
                ViewBag.DanhMucDangChon = danhMuc;
                ViewBag.Keyword = keyword;
                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            }

            return View();
        }
    }
}
