using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class DonHangController : NguoiDungControllerBase
    {
        public async Task<IActionResult> Index(string? trangThai = null)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (customer == null)
            {
                return RedirectToLogin("/NguoiDung/DonHang");
            }

            if (db != null)
            {
                var query = db.DonHangs
                    .AsNoTracking()
                    .Include(item => item.TrangThaiDonHang)
                    .Include(item => item.ThanhToan)
                    .Include(item => item.GiaoHang)
                    .Include(item => item.ChiTietDonHangs)
                        .ThenInclude(item => item.ChiTietDonHangToppings)
                    .Include(item => item.ChiTietDonHangs)
                        .ThenInclude(item => item.SanPham)
                    .Where(item => item.MaTaiKhoan == customer.MaTaiKhoan);

                if (!string.IsNullOrWhiteSpace(trangThai))
                {
                    query = query.Where(item =>
                        item.TrangThaiDonHang != null &&
                        item.TrangThaiDonHang.MaTrangThaiCode == trangThai);
                }

                ViewBag.KhachHang = customer;
                ViewBag.DonHangs = await query
                    .OrderByDescending(item => item.NgayTao)
                    .ToListAsync();
                ViewBag.TrangThai = trangThai;
                ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            }

            return View();
        }

        public async Task<IActionResult> ChiTiet(long id)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (customer == null)
            {
                return RedirectToLogin($"/NguoiDung/DonHang/ChiTiet/{id}");
            }

            if (db == null)
            {
                return NotFound();
            }

            var donHang = await db.DonHangs
                .AsNoTracking()
                .Include(item => item.TrangThaiDonHang)
                .Include(item => item.ThanhToan)
                .Include(item => item.GiaoHang)
                .Include(item => item.ChiTietDonHangs)
                    .ThenInclude(item => item.ChiTietDonHangToppings)
                .Include(item => item.ChiTietDonHangs)
                    .ThenInclude(item => item.SanPham)
                .FirstOrDefaultAsync(item =>
                    item.MaDonHang == id &&
                    item.MaTaiKhoan == customer.MaTaiKhoan);

            if (donHang == null)
            {
                return NotFound();
            }

            ViewBag.KhachHang = customer;
            ViewBag.SoLuongGioHang = await GetCartQuantityAsync();
            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Huy(long id, string? lyDoHuy = null)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null || customer == null)
            {
                return RedirectToLogin("/NguoiDung/DonHang");
            }

            var donHang = await db.DonHangs
                .Include(item => item.TrangThaiDonHang)
                .FirstOrDefaultAsync(item =>
                    item.MaDonHang == id &&
                    item.MaTaiKhoan == customer.MaTaiKhoan);

            if (donHang == null)
            {
                return NotFound();
            }

            var currentStatus = donHang.TrangThaiDonHang?.MaTrangThaiCode;
            if (currentStatus is "DANG_GIAO" or "HOAN_THANH" or "DA_HUY")
            {
                TempData["NguoiDungToast"] = "Đơn hàng hiện không thể hủy.";
                return RedirectToAction("Index");
            }

            var cancelStatus = await db.TrangThaiDonHangs
                .FirstOrDefaultAsync(item => item.MaTrangThaiCode == "DA_HUY");

            if (cancelStatus == null)
            {
                cancelStatus = new TrangThaiDonHang
                {
                    MaTrangThaiCode = "DA_HUY",
                    TenTrangThai = "Đã hủy"
                };
                db.TrangThaiDonHangs.Add(cancelStatus);
                await db.SaveChangesAsync();
            }

            donHang.MaTrangThai = cancelStatus.MaTrangThai;
            donHang.LyDoHuy = lyDoHuy?.Trim();
            donHang.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            TempData["NguoiDungToast"] = "Đã gửi yêu cầu hủy đơn hàng.";
            return RedirectToAction("Index");
        }
    }
}
