using DACN.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Controllers
{
    public class ThanhToanController : CustomerControllerBase
    {
        public async Task<IActionResult> Index()
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null)
            {
                TempData["Toast"] = "Chưa cấu hình DataContext cho hệ thống.";
                return RedirectToAction("Index", "GioHang");
            }

            if (customer == null)
            {
                return RedirectToCustomerLogin("/ThanhToan");
            }

            var gioHang = await LayGioHangDayDuAsync(db, customer.MaTaiKhoan);
            var chiTietGioHang = gioHang?.ChiTietGioHangs.ToList() ?? new List<ChiTietGioHang>();
            if (!chiTietGioHang.Any())
            {
                TempData["Toast"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "GioHang");
            }

            try
            {
                var tamTinh = chiTietGioHang.Sum(TinhThanhTienGioHang);
                var phiGiaoHang = tamTinh >= 250000m ? 0m : 15000m;

                ViewBag.KhachHang = customer;
                ViewBag.GioHang = gioHang;
                ViewBag.ChiTietGioHang = chiTietGioHang;
                ViewBag.TamTinh = tamTinh;
                ViewBag.PhiGiaoHang = phiGiaoHang;
                ViewBag.TongThanhToan = tamTinh + phiGiaoHang;
                ViewBag.SoLuongGioHang = chiTietGioHang.Sum(item => item.SoLuong);
            }
            catch (Exception ex)
            {
                TempData["Toast"] = "Lỗi khi tính toán giỏ hàng: " + ex.Message;
                return RedirectToAction("Index", "GioHang");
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
                TempData["Toast"] = "Chưa cấu hình DataContext cho hệ thống.";
                return RedirectToAction("Index", "GioHang");
            }

            if (customer == null)
            {
                return RedirectToCustomerLogin("/ThanhToan");
            }

            if (string.IsNullOrWhiteSpace(tenNguoiNhan) ||
                string.IsNullOrWhiteSpace(soDienThoaiNhan) ||
                soDienThoaiNhan.Trim().Length < 9)
            {
                TempData["Toast"] = "Vui lòng nhập đầy đủ thông tin người nhận.";
                return RedirectToAction("Index");
            }

            var gioHang = await LayGioHangDayDuAsync(db, customer.MaTaiKhoan);
            var chiTietGioHang = gioHang?.ChiTietGioHangs.ToList() ?? new List<ChiTietGioHang>();
            if (!chiTietGioHang.Any())
            {
                TempData["Toast"] = "Giỏ hàng đang trống.";
                return RedirectToAction("Index", "GioHang");
            }

            try
            {
                var tamTinh = chiTietGioHang.Sum(TinhThanhTienGioHang);
                var phiGiaoHang = string.Equals(hinhThucNhanHang, "TU_DEN_LAY", StringComparison.OrdinalIgnoreCase) || tamTinh >= 250000m
                    ? 0m
                    : 15000m;
                var maGiamGia = await LayMaGiamGiaHopLeAsync(db, maCode, tamTinh);
                var tienGiam = TinhTienGiam(maGiamGia, tamTinh);
                var tongThanhToan = tamTinh - tienGiam + phiGiaoHang;
                var trangThaiId = await GetOrCreateOrderStatusIdAsync(db);
                var orderCode = $"CF{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(10, 99)}";
                var diaChiDayDu = string.Join(", ", new[] { diaChiChiTiet, phuongXa, quanHuyen, tinhThanh }
                    .Where(item => !string.IsNullOrWhiteSpace(item)));

                await using var transaction = await db.Database.BeginTransactionAsync();
                var donHang = new DonHang
                {
                    MaDonHangCode = orderCode,
                    MaTaiKhoan = customer.MaTaiKhoan,
                    MaGiamGia = maGiamGia?.MaGiamGiaId,
                    MaTrangThai = trangThaiId,
                    HinhThucNhanHang = ChuanHoaHinhThucNhanHang(hinhThucNhanHang),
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

                db.LichSuTrangThaiDonHangs.Add(new LichSuTrangThaiDonHang
                {
                    MaDonHang = donHang.MaDonHang,
                    MaTrangThai = trangThaiId,
                    MaTaiKhoanThayDoi = customer.MaTaiKhoan,
                    GhiChu = "Khach hang tao don hang.",
                    ThoiGianThayDoi = DateTime.Now
                });

                foreach (var item in chiTietGioHang)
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

                db.ThanhToans.Add(new ThanhToan
                {
                    MaDonHang = donHang.MaDonHang,
                    PhuongThucThanhToan = ChuanHoaPhuongThucThanhToan(phuongThucThanhToan),
                    TrangThaiThanhToan = phuongThucThanhToan == "TIEN_MAT" ? "CHO_THANH_TOAN" : "CHO_THANH_TOAN",
                    SoTien = tongThanhToan,
                    NgayTao = DateTime.Now
                });

                if (donHang.HinhThucNhanHang == "GIAO_HANG")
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

                db.ChiTietGioHangs.RemoveRange(chiTietGioHang);
                if (gioHang != null)
                {
                    gioHang.NgayCapNhat = DateTime.Now;
                }

                await db.SaveChangesAsync();
                await transaction.CommitAsync();
                TempData["Toast"] = $"Đặt hàng thành công. Mã đơn: #{orderCode}";
                return RedirectToAction("HoanTat", new { id = donHang.MaDonHang });
            }
            catch (Exception ex)
            {
                TempData["Toast"] = "Lỗi khi lưu đơn hàng vào database: " + GetDatabaseError(ex);
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult DatHang(long? id = null)
        {
            if (id.HasValue)
            {
                return RedirectToAction("HoanTat", new { id = id.Value });
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> HoanTat(long id)
        {
            var db = Db;
            var customer = await GetCurrentCustomerAsync();
            if (db == null)
            {
                TempData["Toast"] = "Chua cau hinh DataContext cho he thong.";
                return RedirectToAction("Index", "Home");
            }

            if (customer == null)
            {
                return RedirectToCustomerLogin($"/ThanhToan/HoanTat/{id}");
            }

            var donHang = await db.DonHangs
                .AsNoTracking()
                .Include(item => item.TrangThaiDonHang)
                .Include(item => item.ThanhToan)
                .Include(item => item.GiaoHang)
                .Include(item => item.MaGiamGiaNavigation)
                .Include(item => item.LichSuTrangThaiDonHangs)
                    .ThenInclude(item => item.TrangThaiDonHang)
                .Include(item => item.ChiTietDonHangs)
                    .ThenInclude(item => item.ChiTietDonHangToppings)
                .Include(item => item.ChiTietDonHangs)
                    .ThenInclude(item => item.SanPham)
                .FirstOrDefaultAsync(item =>
                    item.MaDonHang == id &&
                    item.MaTaiKhoan == customer.MaTaiKhoan);

            if (donHang == null)
            {
                TempData["Toast"] = "Khong tim thay don hang.";
                return RedirectToAction("Index", "Home");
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
                return RedirectToCustomerLogin($"/ThanhToan/HoanTat/{id}");
            }

            var donHang = await db.DonHangs
                .Include(item => item.TrangThaiDonHang)
                .Include(item => item.ThanhToan)
                .Include(item => item.GiaoHang)
                .FirstOrDefaultAsync(item =>
                    item.MaDonHang == id &&
                    item.MaTaiKhoan == customer.MaTaiKhoan);

            if (donHang == null)
            {
                TempData["Toast"] = "Khong tim thay don hang.";
                return RedirectToAction("Index", "Home");
            }

            var currentStatus = donHang.TrangThaiDonHang?.MaTrangThaiCode;
            if (currentStatus is "DANG_GIAO" or "HOAN_THANH" or "DA_HUY")
            {
                TempData["Toast"] = "Don hang hien khong the huy.";
                return RedirectToAction("HoanTat", new { id });
            }

            var cancelStatus = await GetOrCreateStatusAsync(db, "DA_HUY");
            donHang.MaTrangThai = cancelStatus.MaTrangThai;
            donHang.LyDoHuy = string.IsNullOrWhiteSpace(lyDoHuy) ? "Khach hang huy don." : lyDoHuy.Trim();
            donHang.NgayCapNhat = DateTime.Now;

            if (donHang.GiaoHang != null)
            {
                donHang.GiaoHang.TrangThaiGiaoHang = "DA_HUY";
            }

            if (donHang.ThanhToan != null && donHang.ThanhToan.TrangThaiThanhToan != "DA_THANH_TOAN")
            {
                donHang.ThanhToan.TrangThaiThanhToan = "THAT_BAI";
            }

            db.LichSuTrangThaiDonHangs.Add(new LichSuTrangThaiDonHang
            {
                MaDonHang = donHang.MaDonHang,
                MaTrangThai = cancelStatus.MaTrangThai,
                MaTaiKhoanThayDoi = customer.MaTaiKhoan,
                GhiChu = donHang.LyDoHuy,
                ThoiGianThayDoi = DateTime.Now
            });

            await db.SaveChangesAsync();
            TempData["Toast"] = "Da huy don hang.";
            return RedirectToAction("HoanTat", new { id });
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

        private static decimal TinhThanhTienGioHang(ChiTietGioHang chiTiet)
        {
            var tienTopping = chiTiet.ChiTietGioHangToppings
                .Sum(topping => topping.DonGia * topping.SoLuong);
            return (chiTiet.DonGia + tienTopping) * chiTiet.SoLuong;
        }

        private static async Task<MaGiamGia?> LayMaGiamGiaHopLeAsync(DataContext db, string? maCode, decimal tamTinh)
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
                    (item.GioiHanSuDung == null || item.SoLanDaDung < item.GioiHanSuDung));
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

        private static async Task<TrangThaiDonHang> GetOrCreateStatusAsync(DataContext db, string code)
        {
            var status = await db.TrangThaiDonHangs
                .FirstOrDefaultAsync(item => item.MaTrangThaiCode == code);

            if (status != null)
            {
                return status;
            }

            status = new TrangThaiDonHang
            {
                MaTrangThaiCode = code,
                TenTrangThai = TenTrangThaiDonHang(code)
            };
            db.TrangThaiDonHangs.Add(status);
            await db.SaveChangesAsync();
            return status;
        }

        private static string TenTrangThaiDonHang(string code)
        {
            return code switch
            {
                "CHO_XAC_NHAN" => "Cho xac nhan",
                "DANG_PHA" => "Dang pha che",
                "DANG_GIAO" => "Dang giao",
                "HOAN_THANH" => "Hoan thanh",
                "DA_HUY" => "Da huy",
                _ => code
            };
        }

        private static string ChuanHoaHinhThucNhanHang(string value)
        {
            return value == "TU_DEN_LAY" ? "TU_DEN_LAY" : "GIAO_HANG";
        }

        private static string ChuanHoaPhuongThucThanhToan(string value)
        {
            string[] allowed = { "TIEN_MAT", "CHUYEN_KHOAN", "MOMO", "VNPAY", "ZALOPAY", "THE" };
            return allowed.Contains(value) ? value : "TIEN_MAT";
        }

        private static string GetDatabaseError(Exception ex)
        {
            var baseException = ex.GetBaseException();
            return string.IsNullOrWhiteSpace(baseException.Message) ? ex.Message : baseException.Message;
        }
    }
}
