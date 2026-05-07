using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NguoiDung.Controllers
{
    [Area("NguoiDung")]
    public class ThanhToanController : NguoiDungControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (customer == null)
            {
                return RedirectToLogin("/NguoiDung/ThanhToan");
            }

            if (db != null)
            {
                var gioHang = await LayGioHangDayDuAsync(db, customer.MaTaiKhoan);
                var chiTiet = gioHang?.ChiTietGioHangs.ToList() ?? new List<ChiTietGioHang>();
                var tamTinh = chiTiet.Sum(TinhThanhTienGioHang);
                var phiGiaoHang = tamTinh > 0 && tamTinh < 250000m ? 15000m : 0m;

                ViewBag.KhachHang = customer;
                ViewBag.GioHang = gioHang;
                ViewBag.ChiTietGioHang = chiTiet;
                ViewBag.TamTinh = tamTinh;
                ViewBag.PhiGiaoHang = phiGiaoHang;
                ViewBag.TongThanhToan = tamTinh + phiGiaoHang;
                ViewBag.SoLuongGioHang = chiTiet.Sum(item => item.SoLuong);

                var now = DateTime.Now;
                ViewBag.MaGiamGias = await db.MaGiamGias
                    .AsNoTracking()
                    .Where(item =>
                        item.DangHoatDong &&
                        item.NgayBatDau <= now &&
                        item.NgayKetThuc >= now &&
                        item.GiaTriDonHangToiThieu <= tamTinh &&
                        (item.GioiHanSuDung == null || item.SoLanDaDung < item.GioiHanSuDung))
                    .OrderBy(item => item.NgayKetThuc)
                    .Take(8)
                    .ToListAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatHang(
            string tenNguoiNhan,
            string soDienThoaiNhan,
            string? emailNhan,
            string? tinhThanh,
            string? quanHuyen,
            string? phuongXa,
            string? diaChiChiTiet,
            string? ghiChuKhachHang,
            string phuongThucThanhToan = "TIEN_MAT",
            string hinhThucNhanHang = "GIAO_HANG",
            string? maCode = null)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null)
            {
                TempData["NguoiDungToast"] = "Chưa cấu hình DataContext cho hệ thống.";
                return RedirectToAction("Index", "GioHang", new { area = "NguoiDung" });
            }

            if (customer == null)
            {
                return RedirectToLogin("/NguoiDung/ThanhToan");
            }

            if (string.IsNullOrWhiteSpace(tenNguoiNhan) ||
                string.IsNullOrWhiteSpace(soDienThoaiNhan) ||
                soDienThoaiNhan.Trim().Length < 9)
            {
                TempData["NguoiDungToast"] = "Vui lòng nhập đầy đủ thông tin người nhận.";
                return RedirectToAction("Index");
            }

            var gioHang = await LayGioHangDayDuAsync(db, customer.MaTaiKhoan);
            var chiTiet = gioHang?.ChiTietGioHangs.ToList() ?? new List<ChiTietGioHang>();
            if (!chiTiet.Any())
            {
                TempData["NguoiDungToast"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "GioHang", new { area = "NguoiDung" });
            }

            try
            {
                var tamTinh = chiTiet.Sum(TinhThanhTienGioHang);
                var normalizedReceiveType = hinhThucNhanHang == "TU_DEN_LAY" ? "TU_DEN_LAY" : "GIAO_HANG";
                var phiGiaoHang = normalizedReceiveType == "TU_DEN_LAY" || tamTinh >= 250000m ? 0m : 15000m;
                var maGiamGia = await LayMaGiamGiaHopLeAsync(db, maCode, tamTinh, customer.MaTaiKhoan);
                var tienGiam = TinhTienGiam(maGiamGia, tamTinh);
                var trangThaiId = await GetOrCreateOrderStatusIdAsync(db);
                var orderCode = $"CF{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(10, 99)}";
                var diaChiDayDu = string.Join(", ", new[] { diaChiChiTiet, phuongXa, quanHuyen, tinhThanh }
                    .Where(item => !string.IsNullOrWhiteSpace(item)));

                var donHang = new DonHang
                {
                    MaDonHangCode = orderCode,
                    MaTaiKhoan = customer.MaTaiKhoan,
                    MaGiamGia = maGiamGia?.MaGiamGiaId,
                    MaTrangThai = trangThaiId,
                    HinhThucNhanHang = normalizedReceiveType,
                    TenNguoiNhan = tenNguoiNhan.Trim(),
                    SoDienThoaiNhan = soDienThoaiNhan.Trim(),
                    EmailNhan = string.IsNullOrWhiteSpace(emailNhan) ? customer.Email : emailNhan.Trim(),
                    TinhThanh = tinhThanh?.Trim(),
                    QuanHuyen = quanHuyen?.Trim(),
                    PhuongXa = phuongXa?.Trim(),
                    DiaChiChiTiet = diaChiChiTiet?.Trim(),
                    DiaChiDayDu = diaChiDayDu,
                    TongTienHang = tamTinh,
                    TienGiamGia = tienGiam,
                    PhiGiaoHang = phiGiaoHang,
                    GhiChuKhachHang = ghiChuKhachHang?.Trim(),
                    NgayTao = DateTime.Now
                };

                db.DonHangs.Add(donHang);
                await db.SaveChangesAsync();

                foreach (var item in chiTiet)
                {
                    var tienTopping = item.ChiTietGioHangToppings.Sum(topping => topping.DonGia * topping.SoLuong);
                    var chiTietDonHang = new ChiTietDonHang
                    {
                        MaDonHang = donHang.MaDonHang,
                        MaSanPham = item.MaSanPham,
                        MaKichCo = item.MaKichCo,
                        TenSanPham = item.SanPham?.TenSanPham ?? "Sản phẩm",
                        TenKichCo = item.KichCo?.TenKichCo ?? "Mặc định",
                        SoLuong = item.SoLuong,
                        MucDuong = item.MucDuong,
                        MucDa = item.MucDa,
                        DonGia = item.DonGia,
                        TongTienTopping = tienTopping,
                        GhiChu = item.GhiChu
                    };

                    db.ChiTietDonHangs.Add(chiTietDonHang);
                    await db.SaveChangesAsync();

                    foreach (var topping in item.ChiTietGioHangToppings)
                    {
                        db.ChiTietDonHangToppings.Add(new ChiTietDonHangTopping
                        {
                            MaChiTietDonHang = chiTietDonHang.MaChiTietDonHang,
                            MaTopping = topping.MaTopping,
                            TenTopping = topping.Topping?.TenTopping ?? "Topping",
                            SoLuong = topping.SoLuong,
                            DonGia = topping.DonGia
                        });
                    }
                }

                var tongThanhToan = tamTinh - tienGiam + phiGiaoHang;
                db.ThanhToans.Add(new ThanhToan
                {
                    MaDonHang = donHang.MaDonHang,
                    PhuongThucThanhToan = ChuanHoaPhuongThucThanhToan(phuongThucThanhToan),
                    TrangThaiThanhToan = "CHO_THANH_TOAN",
                    SoTien = tongThanhToan,
                    NgayTao = DateTime.Now
                });

                if (normalizedReceiveType == "GIAO_HANG")
                {
                    db.GiaoHangs.Add(new GiaoHang
                    {
                        MaDonHang = donHang.MaDonHang,
                        TrangThaiGiaoHang = "CHO_GIAO",
                        PhiGiaoHang = phiGiaoHang,
                        NgayTao = DateTime.Now
                    });
                }

                if (maGiamGia != null)
                {
                    maGiamGia.SoLanDaDung += 1;
                    var maDaNhan = await db.TaiKhoanMaGiamGias
                        .FirstOrDefaultAsync(item =>
                            item.MaTaiKhoan == customer.MaTaiKhoan &&
                            item.MaGiamGia == maGiamGia.MaGiamGiaId &&
                            !item.DaSuDung);

                    if (maDaNhan != null)
                    {
                        maDaNhan.DaSuDung = true;
                        maDaNhan.NgaySuDung = DateTime.Now;
                    }
                }

                db.ChiTietGioHangs.RemoveRange(chiTiet);
                if (gioHang != null)
                {
                    gioHang.NgayCapNhat = DateTime.Now;
                }

                await db.SaveChangesAsync();
                TempData["NguoiDungToast"] = $"Đặt hàng thành công. Mã đơn: #{orderCode}";
                return RedirectToAction("Index", "DonHang", new { area = "NguoiDung" });
            }
            catch (Exception ex)
            {
                TempData["NguoiDungToast"] = "Lỗi khi xử lý đơn hàng: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        private static async Task<GioHang?> LayGioHangDayDuAsync(DataContext db, long customerId)
        {
            return await db.GioHangs
                .Include(item => item.ChiTietGioHangs)
                    .ThenInclude(item => item.SanPham)
                .Include(item => item.ChiTietGioHangs)
                    .ThenInclude(item => item.KichCo)
                .Include(item => item.ChiTietGioHangs)
                    .ThenInclude(item => item.ChiTietGioHangToppings)
                        .ThenInclude(item => item.Topping)
                .FirstOrDefaultAsync(item => item.MaTaiKhoan == customerId);
        }

        private static async Task<MaGiamGia?> LayMaGiamGiaHopLeAsync(DataContext db, string? maCode, decimal tamTinh, long customerId)
        {
            if (string.IsNullOrWhiteSpace(maCode))
            {
                return null;
            }

            var now = DateTime.Now;
            var normalizedCode = maCode.Trim().ToUpperInvariant();
            return await db.MaGiamGias
                .FirstOrDefaultAsync(item =>
                    item.MaCode == normalizedCode &&
                    item.DangHoatDong &&
                    item.NgayBatDau <= now &&
                    item.NgayKetThuc >= now &&
                    item.GiaTriDonHangToiThieu <= tamTinh &&
                    (item.GioiHanSuDung == null || item.SoLanDaDung < item.GioiHanSuDung) &&
                    (!db.TaiKhoanMaGiamGias.Any(tkmg =>
                        tkmg.MaGiamGia == item.MaGiamGiaId &&
                        tkmg.MaTaiKhoan == customerId) ||
                     db.TaiKhoanMaGiamGias.Any(tkmg =>
                        tkmg.MaGiamGia == item.MaGiamGiaId &&
                        tkmg.MaTaiKhoan == customerId &&
                        !tkmg.DaSuDung)));
        }

        private static decimal TinhTienGiam(MaGiamGia? maGiamGia, decimal tamTinh)
        {
            if (maGiamGia == null)
            {
                return 0m;
            }

            var tienGiam = maGiamGia.LoaiGiamGia == "PHAN_TRAM"
                ? tamTinh * maGiamGia.GiaTriGiam / 100m
                : maGiamGia.GiaTriGiam;

            if (maGiamGia.SoTienGiamToiDa.HasValue)
            {
                tienGiam = Math.Min(tienGiam, maGiamGia.SoTienGiamToiDa.Value);
            }

            return Math.Min(tienGiam, tamTinh);
        }

        private static async Task<int> GetOrCreateOrderStatusIdAsync(DataContext db)
        {
            var status = await db.TrangThaiDonHangs
                .FirstOrDefaultAsync(item => item.MaTrangThaiCode == "CHO_XAC_NHAN");

            if (status != null)
            {
                return status.MaTrangThai;
            }

            status = new TrangThaiDonHang
            {
                MaTrangThaiCode = "CHO_XAC_NHAN",
                TenTrangThai = "Chờ xác nhận"
            };
            db.TrangThaiDonHangs.Add(status);
            await db.SaveChangesAsync();
            return status.MaTrangThai;
        }

        private static string ChuanHoaPhuongThucThanhToan(string value)
        {
            string[] allowed = { "TIEN_MAT", "CHUYEN_KHOAN", "MOMO", "VNPAY", "ZALOPAY", "THE" };
            return allowed.Contains(value) ? value : "TIEN_MAT";
        }
    }
}
