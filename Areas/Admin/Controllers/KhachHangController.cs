using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhachHangController : AdminControllerBase
    {
        public async Task<IActionResult> Index(string? keyword = null)
        {
            if (!await PrepareAdminLayoutAsync())
            {
                return RedirectToAdminLogin("/Admin/KhachHang");
            }

            var db = Db;
            if (db != null)
            {
                var query = db.TaiKhoans
                    .AsNoTracking()
                    .Include(item => item.VaiTro)
                    .Include(item => item.DonHangs)
                    .Where(item => item.VaiTro != null && item.VaiTro.TenVaiTro == "KHACH_HANG");

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var key = keyword.Trim();
                    query = query.Where(item =>
                        item.HoTen.Contains(key) ||
                        item.Email.Contains(key) ||
                        (item.SoDienThoai != null && item.SoDienThoai.Contains(key)));
                }

                ViewBag.KhachHangs = await query.OrderByDescending(item => item.NgayTao).Take(150).ToListAsync();
                ViewBag.Keyword = keyword;
            }

            return View();
        }
    }
}
