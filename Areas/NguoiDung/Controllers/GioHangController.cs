using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class GioHangController : NguoiDungControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            ViewBag.IsSignedIn = customer != null;
            ViewBag.KhachHang = customer;

            if (db != null && customer != null)
            {
                var gioHang = await LayGioHangDayDuAsync(db, customer.MaTaiKhoan, asNoTracking: true);
                var chiTiet = gioHang?.ChiTietGioHangs
                    .OrderByDescending(item => item.NgayTao)
                    .ToList() ?? new List<ChiTietGioHang>();

                ViewBag.GioHang = gioHang;
                ViewBag.ChiTietGioHang = chiTiet;
                ViewBag.TamTinh = chiTiet.Sum(TinhThanhTienGioHang);
                ViewBag.SoLuongGioHang = chiTiet.Sum(item => item.SoLuong);
            }
            else
            {
                ViewBag.ChiTietGioHang = new List<ChiTietGioHang>();
                ViewBag.TamTinh = 0m;
                ViewBag.SoLuongGioHang = 0;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Them(
            long maSanPham,
            int? maKichCo,
            int[]? maToppings,
            int soLuong = 1,
            byte mucDuong = 100,
            byte mucDa = 100,
            string? ghiChu = null)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null)
            {
                TempData["NguoiDungToast"] = "Chưa cấu hình DataContext cho hệ thống.";
                return RedirectToAction("Index");
            }

            if (customer == null)
            {
                TempData["NguoiDungToast"] = "Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng.";
                return RedirectToLogin("/NguoiDung/Home");
            }

            var sanPham = await db.SanPhams
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.MaSanPham == maSanPham && item.ConBan);

            if (sanPham == null)
            {
                TempData["NguoiDungToast"] = "Sản phẩm không tồn tại hoặc đã ngừng bán.";
                return RedirectToAction("Index", "Home", new { area = "NguoiDung" });
            }

            var kichCo = maKichCo.HasValue
                ? await db.SanPhamKichCos
                    .AsNoTracking()
                    .Where(item =>
                        item.MaSanPham == maSanPham &&
                        item.MaKichCo == maKichCo.Value &&
                        item.ConBan &&
                        item.KichCo != null)
                    .Select(item => item.KichCo)
                    .FirstOrDefaultAsync()
                : await db.SanPhamKichCos
                    .AsNoTracking()
                    .Where(item => item.MaSanPham == maSanPham && item.ConBan && item.KichCo != null)
                    .OrderBy(item => item.KichCo!.GiaThem)
                    .Select(item => item.KichCo)
                    .FirstOrDefaultAsync();

            if (kichCo == null)
            {
                TempData["NguoiDungToast"] = "Sản phẩm chưa có kích cỡ khả dụng.";
                return RedirectToAction("Index", "Home", new { area = "NguoiDung" });
            }

            var gioHang = await GetOrCreateCartAsync(db, customer.MaTaiKhoan);
            var normalizedNote = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
            var selectedToppings = (maToppings ?? Array.Empty<int>()).Distinct().ToList();
            var soLuongThem = Math.Clamp(soLuong, 1, 99);
            var donGia = sanPham.GiaGoc + kichCo.GiaThem;
            var chiTiet = new ChiTietGioHang
            {
                MaGioHang = gioHang.MaGioHang,
                MaSanPham = maSanPham,
                MaKichCo = kichCo.MaKichCo,
                SoLuong = soLuongThem,
                MucDuong = ChuanHoaMuc(mucDuong),
                MucDa = ChuanHoaMuc(mucDa),
                GhiChu = normalizedNote,
                DonGia = donGia,
                NgayTao = DateTime.Now
            };

            db.ChiTietGioHangs.Add(chiTiet);
            gioHang.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            if (selectedToppings.Any())
            {
                var toppings = await db.SanPhamToppings
                    .AsNoTracking()
                    .Where(item =>
                        item.MaSanPham == maSanPham &&
                        selectedToppings.Contains(item.MaTopping) &&
                        item.Topping != null &&
                        item.Topping.ConBan)
                    .Select(item => item.Topping!)
                    .ToListAsync();

                foreach (var topping in toppings)
                {
                    db.ChiTietGioHangToppings.Add(new ChiTietGioHangTopping
                    {
                        MaChiTietGioHang = chiTiet.MaChiTietGioHang,
                        MaTopping = topping.MaTopping,
                        SoLuong = 1,
                        DonGia = topping.Gia
                    });
                }

                await db.SaveChangesAsync();
            }

            TempData["NguoiDungToast"] = "Đã thêm sản phẩm vào giỏ hàng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(long maChiTietGioHang, int soLuong)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null || customer == null)
            {
                return RedirectToLogin("/NguoiDung/GioHang");
            }

            var chiTiet = await db.ChiTietGioHangs
                .Include(item => item.GioHang)
                .FirstOrDefaultAsync(item =>
                    item.MaChiTietGioHang == maChiTietGioHang &&
                    item.GioHang != null &&
                    item.GioHang.MaTaiKhoan == customer.MaTaiKhoan);

            if (chiTiet != null)
            {
                chiTiet.SoLuong = Math.Clamp(soLuong, 1, 99);
                if (chiTiet.GioHang != null)
                {
                    chiTiet.GioHang.NgayCapNhat = DateTime.Now;
                }

                await db.SaveChangesAsync();
                TempData["NguoiDungToast"] = "Đã cập nhật giỏ hàng.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(long maChiTietGioHang)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null || customer == null)
            {
                return RedirectToLogin("/NguoiDung/GioHang");
            }

            var chiTiet = await db.ChiTietGioHangs
                .Include(item => item.GioHang)
                .FirstOrDefaultAsync(item =>
                    item.MaChiTietGioHang == maChiTietGioHang &&
                    item.GioHang != null &&
                    item.GioHang.MaTaiKhoan == customer.MaTaiKhoan);

            if (chiTiet != null)
            {
                db.ChiTietGioHangs.Remove(chiTiet);
                if (chiTiet.GioHang != null)
                {
                    chiTiet.GioHang.NgayCapNhat = DateTime.Now;
                }

                await db.SaveChangesAsync();
                TempData["NguoiDungToast"] = "Đã xóa sản phẩm khỏi giỏ.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaTatCa()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null || customer == null)
            {
                return RedirectToLogin("/NguoiDung/GioHang");
            }

            var gioHang = await db.GioHangs
                .Include(item => item.ChiTietGioHangs)
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == customer.MaTaiKhoan);

            if (gioHang != null)
            {
                db.ChiTietGioHangs.RemoveRange(gioHang.ChiTietGioHangs);
                gioHang.NgayCapNhat = DateTime.Now;
                await db.SaveChangesAsync();
                TempData["NguoiDungToast"] = "Đã xóa toàn bộ giỏ hàng.";
            }

            return RedirectToAction("Index");
        }

        private static async Task<GioHang?> LayGioHangDayDuAsync(DataContext db, long customerId, bool asNoTracking)
        {
            var query = db.GioHangs
                .Include(item => item.ChiTietGioHangs)
                    .ThenInclude(item => item.SanPham)
                .Include(item => item.ChiTietGioHangs)
                    .ThenInclude(item => item.KichCo)
                .Include(item => item.ChiTietGioHangs)
                    .ThenInclude(item => item.ChiTietGioHangToppings)
                        .ThenInclude(item => item.Topping)
                .Where(item => item.MaTaiKhoan == customerId);

            return asNoTracking
                ? await query.AsNoTracking().FirstOrDefaultAsync()
                : await query.FirstOrDefaultAsync();
        }

        private static byte ChuanHoaMuc(byte value)
        {
            byte[] allowed = { 0, 25, 50, 75, 100 };
            return allowed.Contains(value) ? value : (byte)100;
        }
    }
}
