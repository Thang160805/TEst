using System;
using System.Collections.Generic;

namespace DACN.Models
{
    public class TaiKhoan
    {
        public long MaTaiKhoan { get; set; }
        public int MaVaiTro { get; set; }
        public string HoTen { get; set; } = "";
        public string Email { get; set; } = "";
        public string? SoDienThoai { get; set; }
        public string MatKhauMaHoa { get; set; } = "";
        public string? AnhDaiDien { get; set; }
        public string? GioiTinh { get; set; }
        public DateTime? NgaySinh { get; set; }
        public bool DangHoatDong { get; set; } = true;
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public VaiTro? VaiTro { get; set; }
        public GioHang? GioHang { get; set; }
        public ICollection<TaiKhoanMaGiamGia> TaiKhoanMaGiamGias { get; set; } = new List<TaiKhoanMaGiamGia>();
        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
        public ICollection<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; } = new List<LichSuTrangThaiDonHang>();
        public ICollection<GiaoHang> DonGiaoHangs { get; set; } = new List<GiaoHang>();
        public ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public ICollection<SanPhamYeuThich> SanPhamYeuThichs { get; set; } = new List<SanPhamYeuThich>();
        public ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
    }
}
