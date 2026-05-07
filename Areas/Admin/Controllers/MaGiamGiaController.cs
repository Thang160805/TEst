using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MaGiamGiaController : AdminControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/MaGiamGia");
            }

            var db = Db;
            if (db != null)
            {
                ViewBag.MaGiamGias = await db.MaGiamGias
                    .AsNoTracking()
                    .OrderByDescending(item => item.NgayTao)
                    .Take(150)
                    .ToListAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(long maGiamGiaId, bool dangHoatDong)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/MaGiamGia");
            }

            var db = Db;
            var ma = db == null ? null : await db.MaGiamGias.FirstOrDefaultAsync(item => item.MaGiamGiaId == maGiamGiaId);
            if (ma == null)
            {
                return NotFound();
            }

            ma.DangHoatDong = dangHoatDong;
            await db!.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật mã giảm giá.";
            return RedirectToAction("Index");
        }
    }
}
