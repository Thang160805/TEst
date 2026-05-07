using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhGiaController : AdminControllerBase
    {
        public async Task<IActionResult> Index()
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/DanhGia");
            }

            var db = Db;
            if (db != null)
            {
                ViewBag.DanhGias = await db.DanhGias
                    .AsNoTracking()
                    .Include(item => item.TaiKhoan)
                    .Include(item => item.SanPham)
                    .Include(item => item.DonHang)
                    .OrderByDescending(item => item.NgayTao)
                    .Take(150)
                    .ToListAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatHienThi(long maDanhGia, bool dangHienThi)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/DanhGia");
            }

            var db = Db;
            var danhGia = db == null ? null : await db.DanhGias.FirstOrDefaultAsync(item => item.MaDanhGia == maDanhGia);
            if (danhGia == null)
            {
                return NotFound();
            }

            danhGia.DangHienThi = dangHienThi;
            await db!.SaveChangesAsync();
            TempData["AdminToast"] = "Đã cập nhật đánh giá.";
            return RedirectToAction("Index");
        }
    }
}
