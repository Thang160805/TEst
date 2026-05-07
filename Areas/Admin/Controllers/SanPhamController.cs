using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SanPhamController : AdminControllerBase
    {
        public async Task<IActionResult> Index(int? danhMuc = null, string? keyword = null)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/SanPham");
            }

            var db = Db;
            if (db != null)
            {
                var query = db.SanPhams
                    .AsNoTracking()
                    .Include(item => item.DanhMuc)
                    .Include(item => item.SanPhamKichCos)
                        .ThenInclude(item => item.KichCo)
                    .AsQueryable();

                if (danhMuc.HasValue)
                {
                    query = query.Where(item => item.MaDanhMuc == danhMuc.Value);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var key = keyword.Trim();
                    query = query.Where(item =>
                        item.TenSanPham.Contains(key) ||
                        item.DuongDan.Contains(key) ||
                        (item.ThuongHieu != null && item.ThuongHieu.Contains(key)));
                }

                ViewBag.SanPhams = await query.OrderByDescending(item => item.NgayTao).Take(150).ToListAsync();
                ViewBag.DanhMucs = await db.DanhMucs.AsNoTracking().OrderBy(item => item.TenDanhMuc).ToListAsync();
                ViewBag.DanhMuc = danhMuc;
                ViewBag.Keyword = keyword;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(long maSanPham, decimal giaGoc, bool conBan, bool laSanPhamNoiBat)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/SanPham");
            }

            var db = Db;
            var sanPham = db == null ? null : await db.SanPhams.FirstOrDefaultAsync(item => item.MaSanPham == maSanPham);
            if (sanPham == null)
            {
                return NotFound();
            }

            sanPham.GiaGoc = Math.Max(0m, giaGoc);
            sanPham.ConBan = conBan;
            sanPham.LaSanPhamNoiBat = laSanPhamNoiBat;
            sanPham.NgayCapNhat = DateTime.Now;
            await db!.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction("Index");
        }
    }
}
