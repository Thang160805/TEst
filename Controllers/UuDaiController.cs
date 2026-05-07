using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class UuDaiController : CustomerControllerBase
    {
        public async Task<IActionResult> Index(string? trangThai)
        {
            var db = Db;
            if (db != null)
            {
                var now = DateTime.Now;
                var maGiamGiaQuery = db.MaGiamGias
                    .AsNoTracking()
                    .Where(ma => ma.DangHoatDong && ma.NgayKetThuc >= now);

                if (string.Equals(trangThai, "dang-chay", StringComparison.OrdinalIgnoreCase))
                {
                    maGiamGiaQuery = maGiamGiaQuery.Where(ma => ma.NgayBatDau <= now);
                }
                else if (string.Equals(trangThai, "sap-dien-ra", StringComparison.OrdinalIgnoreCase))
                {
                    maGiamGiaQuery = maGiamGiaQuery.Where(ma => ma.NgayBatDau > now);
                }

                var customerId = CurrentCustomerId;
                var maCuaKhach = customerId == null
                    ? new List<long>()
                    : await db.TaiKhoanMaGiamGias
                        .AsNoTracking()
                        .Where(item => item.MaTaiKhoan == customerId.Value && !item.DaSuDung)
                        .Select(item => item.MaGiamGia)
                        .ToListAsync();

                ViewBag.MaGiamGias = await maGiamGiaQuery
                    .OrderBy(ma => ma.NgayKetThuc)
                    .ToListAsync();
                ViewBag.MaCuaKhach = maCuaKhach;
                ViewBag.TrangThai = trangThai;
                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            }

            return View();
        }
    }
}
