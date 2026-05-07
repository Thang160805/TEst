using System;
using System.Collections.Generic;

namespace DACN.Models
{
    public class VaiTro
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = "";
        public string? MoTa { get; set; }
        public DateTime NgayTao { get; set; }

        public ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
    }

    public class DanhMuc
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = "";
        public string? MoTa { get; set; }
        public string? HinhAnh { get; set; }
        public int ThuTuHienThi { get; set; }
        public bool DangHoatDong { get; set; } = true;
        public DateTime NgayTao { get; set; }

        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }

    public class SanPham
    {
        public long MaSanPham { get; set; }
        public int MaDanhMuc { get; set; }
        public string TenSanPham { get; set; } = "";
        public string DuongDan { get; set; } = "";
        public string? MoTa { get; set; }
        public decimal GiaGoc { get; set; }
        public string? HinhAnh { get; set; }
        public bool LaSanPhamNoiBat { get; set; }
        public bool ConBan { get; set; } = true;
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public string? ThuongHieu { get; set; }

        public DanhMuc? DanhMuc { get; set; }
        public ICollection<SanPhamKichCo> SanPhamKichCos { get; set; } = new List<SanPhamKichCo>();
        public ICollection<SanPhamTopping> SanPhamToppings { get; set; } = new List<SanPhamTopping>();
        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public ICollection<SanPhamYeuThich> SanPhamYeuThichs { get; set; } = new List<SanPhamYeuThich>();
        public ICollection<CongThucSanPham> CongThucSanPhams { get; set; } = new List<CongThucSanPham>();
    }

    public class KichCo
    {
        public int MaKichCo { get; set; }
        public string TenKichCo { get; set; } = "";
        public decimal GiaThem { get; set; }

        public ICollection<SanPhamKichCo> SanPhamKichCos { get; set; } = new List<SanPhamKichCo>();
        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
    }

    public class SanPhamKichCo
    {
        public long MaSanPham { get; set; }
        public int MaKichCo { get; set; }
        public bool ConBan { get; set; } = true;

        public SanPham? SanPham { get; set; }
        public KichCo? KichCo { get; set; }
    }

    public class Topping
    {
        public int MaTopping { get; set; }
        public string TenTopping { get; set; } = "";
        public decimal Gia { get; set; }
        public bool ConBan { get; set; } = true;
        public DateTime NgayTao { get; set; }

        public ICollection<SanPhamTopping> SanPhamToppings { get; set; } = new List<SanPhamTopping>();
        public ICollection<ChiTietGioHangTopping> ChiTietGioHangToppings { get; set; } = new List<ChiTietGioHangTopping>();
        public ICollection<ChiTietDonHangTopping> ChiTietDonHangToppings { get; set; } = new List<ChiTietDonHangTopping>();
    }

    public class SanPhamTopping
    {
        public long MaSanPham { get; set; }
        public int MaTopping { get; set; }

        public SanPham? SanPham { get; set; }
        public Topping? Topping { get; set; }
    }

    public class GioHang
    {
        public long MaGioHang { get; set; }
        public long MaTaiKhoan { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
        public ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();
    }

    public class ChiTietGioHang
    {
        public long MaChiTietGioHang { get; set; }
        public long MaGioHang { get; set; }
        public long MaSanPham { get; set; }
        public int MaKichCo { get; set; }
        public int SoLuong { get; set; }
        public byte MucDuong { get; set; } = 100;
        public byte MucDa { get; set; } = 100;
        public string? GhiChu { get; set; }
        public decimal DonGia { get; set; }
        public DateTime NgayTao { get; set; }

        public GioHang? GioHang { get; set; }
        public SanPham? SanPham { get; set; }
        public KichCo? KichCo { get; set; }
        public ICollection<ChiTietGioHangTopping> ChiTietGioHangToppings { get; set; } = new List<ChiTietGioHangTopping>();
    }

    public class ChiTietGioHangTopping
    {
        public long MaChiTietGioHang { get; set; }
        public int MaTopping { get; set; }
        public int SoLuong { get; set; } = 1;
        public decimal DonGia { get; set; }

        public ChiTietGioHang? ChiTietGioHang { get; set; }
        public Topping? Topping { get; set; }
    }

    public class MaGiamGia
    {
        public long MaGiamGiaId { get; set; }
        public string MaCode { get; set; } = "";
        public string TenMaGiamGia { get; set; } = "";
        public string? MoTa { get; set; }
        public string LoaiGiamGia { get; set; } = "";
        public decimal GiaTriGiam { get; set; }
        public decimal? SoTienGiamToiDa { get; set; }
        public decimal GiaTriDonHangToiThieu { get; set; }
        public int? GioiHanSuDung { get; set; }
        public int SoLanDaDung { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool DangHoatDong { get; set; } = true;
        public DateTime NgayTao { get; set; }

        public ICollection<TaiKhoanMaGiamGia> TaiKhoanMaGiamGias { get; set; } = new List<TaiKhoanMaGiamGia>();
        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    }

    public class TaiKhoanMaGiamGia
    {
        public long MaTaiKhoan { get; set; }
        public long MaGiamGia { get; set; }
        public bool DaSuDung { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime? NgaySuDung { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
        public MaGiamGia? MaGiamGiaNavigation { get; set; }
    }

    public class TrangThaiDonHang
    {
        public int MaTrangThai { get; set; }
        public string MaTrangThaiCode { get; set; } = "";
        public string TenTrangThai { get; set; } = "";

        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
        public ICollection<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; } = new List<LichSuTrangThaiDonHang>();
    }

    public class DonHang
    {
        public long MaDonHang { get; set; }
        public string MaDonHangCode { get; set; } = "";
        public long MaTaiKhoan { get; set; }
        public long? MaGiamGia { get; set; }
        public int MaTrangThai { get; set; }
        public string HinhThucNhanHang { get; set; } = "GIAO_HANG";
        public string TenNguoiNhan { get; set; } = "";
        public string SoDienThoaiNhan { get; set; } = "";
        public string? EmailNhan { get; set; }
        public string? TinhThanh { get; set; }
        public string? QuanHuyen { get; set; }
        public string? PhuongXa { get; set; }
        public string? DiaChiChiTiet { get; set; }
        public string? DiaChiDayDu { get; set; }
        public decimal TongTienHang { get; set; }
        public decimal TienGiamGia { get; set; }
        public decimal PhiGiaoHang { get; set; }
        public decimal TongThanhToan { get; private set; }
        public string? GhiChuKhachHang { get; set; }
        public string? LyDoHuy { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
        public MaGiamGia? MaGiamGiaNavigation { get; set; }
        public TrangThaiDonHang? TrangThaiDonHang { get; set; }
        public ThanhToan? ThanhToan { get; set; }
        public GiaoHang? GiaoHang { get; set; }
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
        public ICollection<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; } = new List<LichSuTrangThaiDonHang>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
    }

    public class ChiTietDonHang
    {
        public long MaChiTietDonHang { get; set; }
        public long MaDonHang { get; set; }
        public long MaSanPham { get; set; }
        public int MaKichCo { get; set; }
        public string TenSanPham { get; set; } = "";
        public string TenKichCo { get; set; } = "";
        public int SoLuong { get; set; }
        public byte MucDuong { get; set; }
        public byte MucDa { get; set; }
        public decimal DonGia { get; set; }
        public decimal TongTienTopping { get; set; }
        public decimal ThanhTien { get; private set; }
        public string? GhiChu { get; set; }

        public DonHang? DonHang { get; set; }
        public SanPham? SanPham { get; set; }
        public KichCo? KichCo { get; set; }
        public ICollection<ChiTietDonHangTopping> ChiTietDonHangToppings { get; set; } = new List<ChiTietDonHangTopping>();
    }

    public class ChiTietDonHangTopping
    {
        public long MaChiTietDonHang { get; set; }
        public int MaTopping { get; set; }
        public string TenTopping { get; set; } = "";
        public int SoLuong { get; set; } = 1;
        public decimal DonGia { get; set; }

        public ChiTietDonHang? ChiTietDonHang { get; set; }
        public Topping? Topping { get; set; }
    }

    public class LichSuTrangThaiDonHang
    {
        public long MaLichSu { get; set; }
        public long MaDonHang { get; set; }
        public int MaTrangThai { get; set; }
        public long? MaTaiKhoanThayDoi { get; set; }
        public string? GhiChu { get; set; }
        public DateTime ThoiGianThayDoi { get; set; }

        public DonHang? DonHang { get; set; }
        public TrangThaiDonHang? TrangThaiDonHang { get; set; }
        public TaiKhoan? TaiKhoanThayDoi { get; set; }
    }

    public class ThanhToan
    {
        public long MaThanhToan { get; set; }
        public long MaDonHang { get; set; }
        public string PhuongThucThanhToan { get; set; } = "";
        public string TrangThaiThanhToan { get; set; } = "CHO_THANH_TOAN";
        public decimal SoTien { get; set; }
        public string? MaGiaoDich { get; set; }
        public DateTime? ThoiGianThanhToan { get; set; }
        public DateTime NgayTao { get; set; }

        public DonHang? DonHang { get; set; }
    }

    public class GiaoHang
    {
        public long MaGiaoHang { get; set; }
        public long MaDonHang { get; set; }
        public long? MaShipper { get; set; }
        public string TrangThaiGiaoHang { get; set; } = "CHO_GIAO";
        public DateTime? ThoiGianDuKienGiao { get; set; }
        public DateTime? ThoiGianGiaoThanhCong { get; set; }
        public decimal PhiGiaoHang { get; set; }
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; }

        public DonHang? DonHang { get; set; }
        public TaiKhoan? Shipper { get; set; }
    }

    public class DanhGia
    {
        public long MaDanhGia { get; set; }
        public long MaTaiKhoan { get; set; }
        public long MaSanPham { get; set; }
        public long MaDonHang { get; set; }
        public byte SoSao { get; set; }
        public string? BinhLuan { get; set; }
        public DateTime NgayTao { get; set; }
        public bool DangHienThi { get; set; } = true;

        public TaiKhoan? TaiKhoan { get; set; }
        public SanPham? SanPham { get; set; }
        public DonHang? DonHang { get; set; }
    }

    public class SanPhamYeuThich
    {
        public long MaTaiKhoan { get; set; }
        public long MaSanPham { get; set; }
        public DateTime NgayTao { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
        public SanPham? SanPham { get; set; }
    }

    public class NguyenLieu
    {
        public int MaNguyenLieu { get; set; }
        public string TenNguyenLieu { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public bool DangHoatDong { get; set; } = true;

        public ICollection<TonKhoNguyenLieu> TonKhoNguyenLieus { get; set; } = new List<TonKhoNguyenLieu>();
        public ICollection<CongThucSanPham> CongThucSanPhams { get; set; } = new List<CongThucSanPham>();
    }

    public class TonKhoNguyenLieu
    {
        public long Id { get; set; }
        public int MaNguyenLieu { get; set; }
        public decimal SoLuongTon { get; set; }
        public decimal SoLuongToiThieu { get; set; }
        public DateTime NgayCapNhat { get; set; }

        public NguyenLieu? NguyenLieu { get; set; }
    }

    public class CongThucSanPham
    {
        public long MaSanPham { get; set; }
        public int MaNguyenLieu { get; set; }
        public decimal SoLuongCan { get; set; }

        public SanPham? SanPham { get; set; }
        public NguyenLieu? NguyenLieu { get; set; }
    }

    public class ThongBao
    {
        public long MaThongBao { get; set; }
        public long MaTaiKhoan { get; set; }
        public string TieuDe { get; set; } = "";
        public string NoiDung { get; set; } = "";
        public string LoaiThongBao { get; set; } = "";
        public bool DaDoc { get; set; }
        public DateTime NgayTao { get; set; }

        public TaiKhoan? TaiKhoan { get; set; }
    }
}
