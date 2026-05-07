using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhMucController : AdminControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/DanhMuc");
            }

            var db = Db;
            if (db != null)
            {
                ViewBag.DanhMucs = await db.DanhMucs
                    .AsNoTracking()
                    .Include(item => item.SanPhams)
                    .OrderBy(item => item.ThuTuHienThi)
                    .ThenBy(item => item.TenDanhMuc)
                    .ToListAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(int maDanhMuc, int thuTuHienThi, bool dangHoatDong)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/DanhMuc");
            }

            var db = Db;
            var danhMuc = db == null ? null : await db.DanhMucs.FirstOrDefaultAsync(item => item.MaDanhMuc == maDanhMuc);
            if (danhMuc == null)
            {
                return NotFound();
            }

            danhMuc.ThuTuHienThi = thuTuHienThi;
            danhMuc.DangHoatDong = dangHoatDong;
            await db!.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật danh mục.";
            return RedirectToAction("Index");
        }
    }
}
