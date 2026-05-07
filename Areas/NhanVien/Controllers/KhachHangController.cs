using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class KhachHangController : NhanVienControllerBase
    {
        public async Task<IActionResult> Index(string? keyword = null)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/KhachHang");
            }

            var db = Db;
            if (db != null)
            {
                var query = db.TaiKhoans
                    .AsNoTracking()
                    .Include(item => item.VaiTro)
                    .Include(item => item.DonHangs)
                        .ThenInclude(item => item.TrangThaiDonHang)
                    .Where(item =>
                        item.VaiTro != null &&
                        item.VaiTro.TenVaiTro == "KHACH_HANG");

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var normalizedKeyword = keyword.Trim();
                    query = query.Where(item =>
                        item.HoTen.Contains(normalizedKeyword) ||
                        item.Email.Contains(normalizedKeyword) ||
                        (item.SoDienThoai != null && item.SoDienThoai.Contains(normalizedKeyword)));
                }

                ViewBag.KhachHangs = await query
                    .OrderByDescending(item => item.NgayTao)
                    .Take(100)
                    .ToListAsync();
                ViewBag.Keyword = keyword;
            }

            return View();
        }
    }
}
