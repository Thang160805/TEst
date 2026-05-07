using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class GioHangController : CustomerControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();

            if (db != null && customer != null)
            {
                var gioHang = await db.GioHangs
                    .AsNoTracking()
                    .Include(item => item.ChiTietGioHangs)
                        .ThenInclude(item => item.SanPham)
                    .Include(item => item.ChiTietGioHangs)
                        .ThenInclude(item => item.KichCo)
                    .Include(item => item.ChiTietGioHangs)
                        .ThenInclude(item => item.ChiTietGioHangToppings)
                            .ThenInclude(item => item.Topping)
                    .FirstOrDefaultAsync(item => item.MaTaiKhoan == customer.MaTaiKhoan);

                var chiTietGioHang = gioHang?.ChiTietGioHangs
                    .OrderByDescending(item => item.NgayTao)
                    .ToList() ?? new List<ChiTietGioHang>();

                ViewBag.KhachHang = customer;
                ViewBag.GioHang = gioHang;
                ViewBag.ChiTietGioHang = chiTietGioHang;
                ViewBag.TamTinh = chiTietGioHang.Sum(TinhThanhTienGioHang);
                ViewBag.SoLuongGioHang = chiTietGioHang.Sum(item => item.SoLuong);
            }
            else
            {
                ViewBag.CanLoginToCheckout = true;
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
                TempData["Toast"] = "Chưa cấu hình DataContext cho hệ thống.";
                return RedirectToAction("Index");
            }

            if (customer == null)
            {
                TempData["Toast"] = "Món có thể lưu tạm trên trình duyệt. Vui lòng đăng nhập để đồng bộ giỏ hàng.";
                return RedirectToCustomerLogin("/GioHang");
            }

            var sanPham = await db.SanPhams
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.MaSanPham == maSanPham && item.ConBan);

            if (sanPham == null)
            {
                TempData["Toast"] = "Sản phẩm không tồn tại hoặc đã ngừng bán.";
                return RedirectToAction("Index", "Menu");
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
                TempData["Toast"] = "Sản phẩm chưa có kích cỡ khả dụng.";
                return RedirectToAction("Index", "Detail", new { id = maSanPham });
            }

            soLuong = Math.Clamp(soLuong, 1, 99);
            mucDuong = ChuanHoaMuc(mucDuong);
            mucDa = ChuanHoaMuc(mucDa);

            var gioHang = await GetOrCreateCartAsync(db, customer.MaTaiKhoan);
            var donGia = sanPham.GiaGoc + kichCo.GiaThem;
            var normalizedNote = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
            var selectedToppingIds = (maToppings ?? Array.Empty<int>())
                .Distinct()
                .ToList();

            try
            {
                ChiTietGioHang? chiTiet = null;
                if (!selectedToppingIds.Any())
                {
                    chiTiet = await db.ChiTietGioHangs
                        .Where(item =>
                            item.MaGioHang == gioHang.MaGioHang &&
                            item.MaSanPham == maSanPham &&
                            item.MaKichCo == kichCo.MaKichCo &&
                            item.MucDuong == mucDuong &&
                            item.MucDa == mucDa &&
                            item.GhiChu == normalizedNote)
                        .Where(item => !db.ChiTietGioHangToppings
                            .Any(topping => topping.MaChiTietGioHang == item.MaChiTietGioHang))
                        .FirstOrDefaultAsync();
                }

                if (chiTiet == null)
                {
                    chiTiet = new ChiTietGioHang
                    {
                        MaGioHang = gioHang.MaGioHang,
                        MaSanPham = maSanPham,
                        MaKichCo = kichCo.MaKichCo,
                        SoLuong = soLuong,
                        MucDuong = mucDuong,
                        MucDa = mucDa,
                        GhiChu = normalizedNote,
                        DonGia = donGia,
                        NgayTao = DateTime.Now
                    };
                    db.ChiTietGioHangs.Add(chiTiet);
                }
                else
                {
                    chiTiet.SoLuong += soLuong;
                    chiTiet.DonGia = donGia;
                }

                gioHang.NgayCapNhat = DateTime.Now;
                await db.SaveChangesAsync();

                if (selectedToppingIds.Any())
                {
                    var toppings = await db.SanPhamToppings
                        .AsNoTracking()
                        .Where(item =>
                            item.MaSanPham == maSanPham &&
                            selectedToppingIds.Contains(item.MaTopping) &&
                            item.Topping != null &&
                            item.Topping.ConBan)
                        .Select(item => item.Topping!)
                        .ToListAsync();

                    foreach (var topping in toppings)
                    {
                        db.ChiTietGioHangToppings.Add(new ChiTietGioHangTopping
                        {
                            MaChiTietGioHang = chiTiet!.MaChiTietGioHang,
                            MaTopping = topping.MaTopping,
                            SoLuong = 1,
                            DonGia = topping.Gia
                        });
                    }

                    await db.SaveChangesAsync();
                }

                TempData["Toast"] = "Đã thêm sản phẩm vào giỏ hàng.";
            }
            catch (Exception ex)
            {
                TempData["Toast"] = "Lỗi khi thêm sản phẩm vào giỏ hàng: " + ex.Message;
            }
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
                return RedirectToCustomerLogin("/GioHang");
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
                TempData["Toast"] = "Đã cập nhật giỏ hàng.";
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
                return RedirectToCustomerLogin("/GioHang");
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
                TempData["Toast"] = "Đã xóa sản phẩm khỏi giỏ.";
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
                return RedirectToCustomerLogin("/GioHang");
            }

            var gioHang = await db.GioHangs
                .Include(item => item.ChiTietGioHangs)
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == customer.MaTaiKhoan);

            if (gioHang != null)
            {
                db.ChiTietGioHangs.RemoveRange(gioHang.ChiTietGioHangs);
                gioHang.NgayCapNhat = DateTime.Now;
                await db.SaveChangesAsync();
                TempData["Toast"] = "Đã xóa toàn bộ giỏ hàng.";
            }

            return RedirectToAction("Index");
        }

        private static decimal TinhThanhTienGioHang(ChiTietGioHang chiTiet)
        {
            var tienTopping = chiTiet.ChiTietGioHangToppings
                .Sum(topping => topping.DonGia * topping.SoLuong);
            return (chiTiet.DonGia + tienTopping) * chiTiet.SoLuong;
        }

        private static byte ChuanHoaMuc(byte value)
        {
            byte[] allowed = { 0, 25, 50, 75, 100 };
            return allowed.Contains(value) ? value : (byte)100;
        }

        private static async Task<GioHang> GetOrCreateCartAsync(DataContext db, long customerId)
        {
            var gioHang = await db.GioHangs
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == customerId);

            if (gioHang != null)
            {
                return gioHang;
            }

            gioHang = new GioHang
            {
                MaTaiKhoan = customerId,
                NgayTao = DateTime.Now
            };
            db.GioHangs.Add(gioHang);
            await db.SaveChangesAsync();
            return gioHang;
        }
    }
}
