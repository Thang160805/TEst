using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhoHangController : AdminControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/KhoHang");
            }

            var db = Db;
            if (db != null)
            {
                ViewBag.TonKhos = await db.TonKhoNguyenLieus
                    .AsNoTracking()
                    .Include(item => item.NguyenLieu)
                    .OrderBy(item => item.MaNguyenLieu)
                    .ToListAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(long id, decimal soLuongTon, decimal soLuongToiThieu)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/KhoHang");
            }

            var db = Db;
            var tonKho = db == null ? null : await db.TonKhoNguyenLieus.FirstOrDefaultAsync(item => item.Id == id);
            if (tonKho == null)
            {
                return NotFound();
            }

            tonKho.SoLuongTon = Math.Max(0m, soLuongTon);
            tonKho.SoLuongToiThieu = Math.Max(0m, soLuongToiThieu);
            tonKho.NgayCapNhat = DateTime.Now;
            await db!.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật tồn kho.";
            return RedirectToAction("Index");
        }
    }
}
