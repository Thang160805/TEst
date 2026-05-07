using Microsoft.EntityFrameworkCore;

namespace DACN.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<VaiTro> VaiTros { get; set; } = null!;
        public DbSet<TaiKhoan> TaiKhoans { get; set; } = null!;
        public DbSet<DanhMuc> DanhMucs { get; set; } = null!;
        public DbSet<SanPham> SanPhams { get; set; } = null!;
        public DbSet<KichCo> KichCos { get; set; } = null!;
        public DbSet<SanPhamKichCo> SanPhamKichCos { get; set; } = null!;
        public DbSet<Topping> Toppings { get; set; } = null!;
        public DbSet<SanPhamTopping> SanPhamToppings { get; set; } = null!;
        public DbSet<GioHang> GioHangs { get; set; } = null!;
        public DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; } = null!;
        public DbSet<ChiTietGioHangTopping> ChiTietGioHangToppings { get; set; } = null!;
        public DbSet<MaGiamGia> MaGiamGias { get; set; } = null!;
        public DbSet<TaiKhoanMaGiamGia> TaiKhoanMaGiamGias { get; set; } = null!;
        public DbSet<TrangThaiDonHang> TrangThaiDonHangs { get; set; } = null!;
        public DbSet<DonHang> DonHangs { get; set; } = null!;
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; } = null!;
        public DbSet<ChiTietDonHangTopping> ChiTietDonHangToppings { get; set; } = null!;
        public DbSet<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; } = null!;
        public DbSet<ThanhToan> ThanhToans { get; set; } = null!;
        public DbSet<GiaoHang> GiaoHangs { get; set; } = null!;
        public DbSet<DanhGia> DanhGias { get; set; } = null!;
        public DbSet<SanPhamYeuThich> SanPhamYeuThichs { get; set; } = null!;
        public DbSet<NguyenLieu> NguyenLieus { get; set; } = null!;
        public DbSet<TonKhoNguyenLieu> TonKhoNguyenLieus { get; set; } = null!;
        public DbSet<CongThucSanPham> CongThucSanPhams { get; set; } = null!;
        public DbSet<ThongBao> ThongBaos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VaiTro>(entity =>
            {
                entity.ToTable("VaiTro");
                entity.HasKey(e => e.MaVaiTro);
                entity.HasIndex(e => e.TenVaiTro).IsUnique();
                entity.Property(e => e.TenVaiTro).HasMaxLength(30).IsUnicode(false);
                entity.Property(e => e.MoTa).HasMaxLength(255);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });

            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.ToTable("TaiKhoan");
                entity.HasKey(e => e.MaTaiKhoan);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.SoDienThoai).IsUnique();
                entity.Property(e => e.HoTen).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(150).IsUnicode(false);
                entity.Property(e => e.SoDienThoai).HasMaxLength(20).IsUnicode(false);
                entity.Property(e => e.MatKhauMaHoa).HasMaxLength(255).IsUnicode(false);
                entity.Property(e => e.AnhDaiDien).HasMaxLength(500);
                entity.Property(e => e.GioiTinh).HasMaxLength(20);
                entity.Property(e => e.DangHoatDong).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.VaiTro)
                    .WithMany(e => e.TaiKhoans)
                    .HasForeignKey(e => e.MaVaiTro)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.ToTable("DanhMuc");
                entity.HasKey(e => e.MaDanhMuc);
                entity.HasIndex(e => e.TenDanhMuc).IsUnique();
                entity.Property(e => e.TenDanhMuc).HasMaxLength(100);
                entity.Property(e => e.MoTa).HasMaxLength(255);
                entity.Property(e => e.HinhAnh).HasMaxLength(500);
                entity.Property(e => e.ThuTuHienThi).HasDefaultValue(0);
                entity.Property(e => e.DangHoatDong).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });

            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("SanPham");
                entity.HasKey(e => e.MaSanPham);
                entity.HasIndex(e => e.DuongDan).IsUnique();
                entity.Property(e => e.TenSanPham).HasMaxLength(150);
                entity.Property(e => e.DuongDan).HasMaxLength(180).IsUnicode(false);
                entity.Property(e => e.GiaGoc).HasPrecision(18, 2);
                entity.Property(e => e.HinhAnh).HasMaxLength(500);
                entity.Property(e => e.LaSanPhamNoiBat).HasDefaultValue(false);
                entity.Property(e => e.ConBan).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.Property(e => e.ThuongHieu).HasMaxLength(50);
                entity.HasOne(e => e.DanhMuc)
                    .WithMany(e => e.SanPhams)
                    .HasForeignKey(e => e.MaDanhMuc)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<KichCo>(entity =>
            {
                entity.ToTable("KichCo");
                entity.HasKey(e => e.MaKichCo);
                entity.HasIndex(e => e.TenKichCo).IsUnique();
                entity.Property(e => e.TenKichCo).HasMaxLength(50);
                entity.Property(e => e.GiaThem).HasPrecision(18, 2).HasDefaultValue(0m);
            });

            modelBuilder.Entity<SanPhamKichCo>(entity =>
            {
                entity.ToTable("SanPham_KichCo");
                entity.HasKey(e => new { e.MaSanPham, e.MaKichCo });
                entity.Property(e => e.ConBan).HasDefaultValue(true);
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.SanPhamKichCos)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.KichCo)
                    .WithMany(e => e.SanPhamKichCos)
                    .HasForeignKey(e => e.MaKichCo)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Topping>(entity =>
            {
                entity.ToTable("Topping");
                entity.HasKey(e => e.MaTopping);
                entity.HasIndex(e => e.TenTopping).IsUnique();
                entity.Property(e => e.TenTopping).HasMaxLength(100);
                entity.Property(e => e.Gia).HasPrecision(18, 2);
                entity.Property(e => e.ConBan).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });

            modelBuilder.Entity<SanPhamTopping>(entity =>
            {
                entity.ToTable("SanPham_Topping");
                entity.HasKey(e => new { e.MaSanPham, e.MaTopping });
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.SanPhamToppings)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.Topping)
                    .WithMany(e => e.SanPhamToppings)
                    .HasForeignKey(e => e.MaTopping)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<GioHang>(entity =>
            {
                entity.ToTable("GioHang");
                entity.HasKey(e => e.MaGioHang);
                entity.HasIndex(e => e.MaTaiKhoan).IsUnique();
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.TaiKhoan)
                    .WithOne(e => e.GioHang)
                    .HasForeignKey<GioHang>(e => e.MaTaiKhoan)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ChiTietGioHang>(entity =>
            {
                entity.ToTable("ChiTietGioHang");
                entity.HasKey(e => e.MaChiTietGioHang);
                entity.Property(e => e.MucDuong).HasDefaultValue((byte)100);
                entity.Property(e => e.MucDa).HasDefaultValue((byte)100);
                entity.Property(e => e.GhiChu).HasMaxLength(255);
                entity.Property(e => e.DonGia).HasPrecision(18, 2);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.GioHang)
                    .WithMany(e => e.ChiTietGioHangs)
                    .HasForeignKey(e => e.MaGioHang)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.ChiTietGioHangs)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.KichCo)
                    .WithMany(e => e.ChiTietGioHangs)
                    .HasForeignKey(e => e.MaKichCo)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ChiTietGioHangTopping>(entity =>
            {
                entity.ToTable("ChiTietGioHang_Topping");
                entity.HasKey(e => new { e.MaChiTietGioHang, e.MaTopping });
                entity.Property(e => e.SoLuong).HasDefaultValue(1);
                entity.Property(e => e.DonGia).HasPrecision(18, 2);
                entity.HasOne(e => e.ChiTietGioHang)
                    .WithMany(e => e.ChiTietGioHangToppings)
                    .HasForeignKey(e => e.MaChiTietGioHang)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Topping)
                    .WithMany(e => e.ChiTietGioHangToppings)
                    .HasForeignKey(e => e.MaTopping)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<MaGiamGia>(entity =>
            {
                entity.ToTable("MaGiamGia");
                entity.HasKey(e => e.MaGiamGiaId);
                entity.HasIndex(e => e.MaCode).IsUnique();
                entity.Property(e => e.MaCode).HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.TenMaGiamGia).HasMaxLength(150);
                entity.Property(e => e.MoTa).HasMaxLength(500);
                entity.Property(e => e.LoaiGiamGia).HasMaxLength(20).IsUnicode(false);
                entity.Property(e => e.GiaTriGiam).HasPrecision(18, 2);
                entity.Property(e => e.SoTienGiamToiDa).HasPrecision(18, 2);
                entity.Property(e => e.GiaTriDonHangToiThieu).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.SoLanDaDung).HasDefaultValue(0);
                entity.Property(e => e.DangHoatDong).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            });

            modelBuilder.Entity<TaiKhoanMaGiamGia>(entity =>
            {
                entity.ToTable("TaiKhoan_MaGiamGia");
                entity.HasKey(e => new { e.MaTaiKhoan, e.MaGiamGia });
                entity.Property(e => e.MaGiamGia).HasColumnName("MaGiamGiaId");
                entity.Property(e => e.DaSuDung).HasDefaultValue(false);
                entity.Property(e => e.NgayNhan).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.TaiKhoan)
                    .WithMany(e => e.TaiKhoanMaGiamGias)
                    .HasForeignKey(e => e.MaTaiKhoan)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.MaGiamGiaNavigation)
                    .WithMany(e => e.TaiKhoanMaGiamGias)
                    .HasForeignKey(e => e.MaGiamGia)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<TrangThaiDonHang>(entity =>
            {
                entity.ToTable("TrangThaiDonHang");
                entity.HasKey(e => e.MaTrangThai);
                entity.HasIndex(e => e.MaTrangThaiCode).IsUnique();
                entity.Property(e => e.MaTrangThaiCode).HasMaxLength(30).IsUnicode(false);
                entity.Property(e => e.TenTrangThai).HasMaxLength(100);
            });

            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.ToTable("DonHang");
                entity.HasKey(e => e.MaDonHang);
                entity.HasIndex(e => e.MaDonHangCode).IsUnique();
                entity.Property(e => e.MaDonHangCode).HasMaxLength(30).IsUnicode(false);
                entity.Property(e => e.HinhThucNhanHang).HasMaxLength(20).IsUnicode(false).HasDefaultValue("GIAO_HANG");
                entity.Property(e => e.TenNguoiNhan).HasMaxLength(100);
                entity.Property(e => e.SoDienThoaiNhan).HasMaxLength(20).IsUnicode(false);
                entity.Property(e => e.EmailNhan).HasMaxLength(150).IsUnicode(false);
                entity.Property(e => e.TinhThanh).HasMaxLength(100);
                entity.Property(e => e.QuanHuyen).HasMaxLength(100);
                entity.Property(e => e.PhuongXa).HasMaxLength(100);
                entity.Property(e => e.DiaChiChiTiet).HasMaxLength(255);
                entity.Property(e => e.DiaChiDayDu).HasMaxLength(500);
                entity.Property(e => e.TongTienHang).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.TienGiamGia).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.PhiGiaoHang).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.TongThanhToan)
                    .HasPrecision(18, 2)
                    .HasComputedColumnSql("([TongTienHang]-[TienGiamGia]+[PhiGiaoHang])", stored: true);
                entity.Property(e => e.GhiChuKhachHang).HasMaxLength(500);
                entity.Property(e => e.LyDoHuy).HasMaxLength(500);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.TaiKhoan)
                    .WithMany(e => e.DonHangs)
                    .HasForeignKey(e => e.MaTaiKhoan)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.MaGiamGiaNavigation)
                    .WithMany(e => e.DonHangs)
                    .HasForeignKey(e => e.MaGiamGia)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.TrangThaiDonHang)
                    .WithMany(e => e.DonHangs)
                    .HasForeignKey(e => e.MaTrangThai)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.ToTable("ChiTietDonHang");
                entity.HasKey(e => e.MaChiTietDonHang);
                entity.Property(e => e.TenSanPham).HasMaxLength(150);
                entity.Property(e => e.TenKichCo).HasMaxLength(50);
                entity.Property(e => e.DonGia).HasPrecision(18, 2);
                entity.Property(e => e.TongTienTopping).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.ThanhTien)
                    .HasPrecision(18, 2)
                    .HasComputedColumnSql("(([DonGia]+[TongTienTopping])*[SoLuong])", stored: true);
                entity.Property(e => e.GhiChu).HasMaxLength(255);
                entity.HasOne(e => e.DonHang)
                    .WithMany(e => e.ChiTietDonHangs)
                    .HasForeignKey(e => e.MaDonHang)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.ChiTietDonHangs)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.KichCo)
                    .WithMany(e => e.ChiTietDonHangs)
                    .HasForeignKey(e => e.MaKichCo)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ChiTietDonHangTopping>(entity =>
            {
                entity.ToTable("ChiTietDonHang_Topping");
                entity.HasKey(e => new { e.MaChiTietDonHang, e.MaTopping });
                entity.Property(e => e.TenTopping).HasMaxLength(100);
                entity.Property(e => e.SoLuong).HasDefaultValue(1);
                entity.Property(e => e.DonGia).HasPrecision(18, 2);
                entity.HasOne(e => e.ChiTietDonHang)
                    .WithMany(e => e.ChiTietDonHangToppings)
                    .HasForeignKey(e => e.MaChiTietDonHang)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Topping)
                    .WithMany(e => e.ChiTietDonHangToppings)
                    .HasForeignKey(e => e.MaTopping)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<LichSuTrangThaiDonHang>(entity =>
            {
                entity.ToTable("LichSuTrangThaiDonHang");
                entity.HasKey(e => e.MaLichSu);
                entity.Property(e => e.GhiChu).HasMaxLength(500);
                entity.Property(e => e.ThoiGianThayDoi).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.DonHang)
                    .WithMany(e => e.LichSuTrangThaiDonHangs)
                    .HasForeignKey(e => e.MaDonHang)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.TrangThaiDonHang)
                    .WithMany(e => e.LichSuTrangThaiDonHangs)
                    .HasForeignKey(e => e.MaTrangThai)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.TaiKhoanThayDoi)
                    .WithMany(e => e.LichSuTrangThaiDonHangs)
                    .HasForeignKey(e => e.MaTaiKhoanThayDoi)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ThanhToan>(entity =>
            {
                entity.ToTable("ThanhToan");
                entity.HasKey(e => e.MaThanhToan);
                entity.HasIndex(e => e.MaDonHang).IsUnique();
                entity.Property(e => e.PhuongThucThanhToan).HasMaxLength(30).IsUnicode(false);
                entity.Property(e => e.TrangThaiThanhToan).HasMaxLength(30).IsUnicode(false).HasDefaultValue("CHO_THANH_TOAN");
                entity.Property(e => e.SoTien).HasPrecision(18, 2);
                entity.Property(e => e.MaGiaoDich).HasMaxLength(100).IsUnicode(false);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.DonHang)
                    .WithOne(e => e.ThanhToan)
                    .HasForeignKey<ThanhToan>(e => e.MaDonHang)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<GiaoHang>(entity =>
            {
                entity.ToTable("GiaoHang");
                entity.HasKey(e => e.MaGiaoHang);
                entity.HasIndex(e => e.MaDonHang).IsUnique();
                entity.Property(e => e.TrangThaiGiaoHang).HasMaxLength(30).IsUnicode(false).HasDefaultValue("CHO_GIAO");
                entity.Property(e => e.PhiGiaoHang).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.GhiChu).HasMaxLength(500);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.DonHang)
                    .WithOne(e => e.GiaoHang)
                    .HasForeignKey<GiaoHang>(e => e.MaDonHang)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.Shipper)
                    .WithMany(e => e.DonGiaoHangs)
                    .HasForeignKey(e => e.MaShipper)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<DanhGia>(entity =>
            {
                entity.ToTable("DanhGia");
                entity.HasKey(e => e.MaDanhGia);
                entity.HasIndex(e => new { e.MaTaiKhoan, e.MaSanPham, e.MaDonHang }).IsUnique();
                entity.Property(e => e.BinhLuan).HasMaxLength(1000);
                entity.Property(e => e.DangHienThi).HasDefaultValue(true);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.TaiKhoan)
                    .WithMany(e => e.DanhGias)
                    .HasForeignKey(e => e.MaTaiKhoan)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.DanhGias)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.DonHang)
                    .WithMany(e => e.DanhGias)
                    .HasForeignKey(e => e.MaDonHang)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<SanPhamYeuThich>(entity =>
            {
                entity.ToTable("SanPhamYeuThich");
                entity.HasKey(e => new { e.MaTaiKhoan, e.MaSanPham });
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.TaiKhoan)
                    .WithMany(e => e.SanPhamYeuThichs)
                    .HasForeignKey(e => e.MaTaiKhoan)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.SanPhamYeuThichs)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<NguyenLieu>(entity =>
            {
                entity.ToTable("NguyenLieu");
                entity.HasKey(e => e.MaNguyenLieu);
                entity.HasIndex(e => e.TenNguyenLieu).IsUnique();
                entity.Property(e => e.TenNguyenLieu).HasMaxLength(150);
                entity.Property(e => e.DonViTinh).HasMaxLength(30);
                entity.Property(e => e.DangHoatDong).HasDefaultValue(true);
            });

            modelBuilder.Entity<TonKhoNguyenLieu>(entity =>
            {
                entity.ToTable("TonKhoNguyenLieu");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SoLuongTon).HasPrecision(18, 3).HasDefaultValue(0m);
                entity.Property(e => e.SoLuongToiThieu).HasPrecision(18, 3).HasDefaultValue(0m);
                entity.Property(e => e.NgayCapNhat).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.NguyenLieu)
                    .WithMany(e => e.TonKhoNguyenLieus)
                    .HasForeignKey(e => e.MaNguyenLieu)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<CongThucSanPham>(entity =>
            {
                entity.ToTable("CongThucSanPham");
                entity.HasKey(e => new { e.MaSanPham, e.MaNguyenLieu });
                entity.Property(e => e.SoLuongCan).HasPrecision(18, 3);
                entity.HasOne(e => e.SanPham)
                    .WithMany(e => e.CongThucSanPhams)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.NguyenLieu)
                    .WithMany(e => e.CongThucSanPhams)
                    .HasForeignKey(e => e.MaNguyenLieu)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ThongBao>(entity =>
            {
                entity.ToTable("ThongBao");
                entity.HasKey(e => e.MaThongBao);
                entity.Property(e => e.TieuDe).HasMaxLength(150);
                entity.Property(e => e.NoiDung).HasMaxLength(1000);
                entity.Property(e => e.LoaiThongBao).HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.DaDoc).HasDefaultValue(false);
                entity.Property(e => e.NgayTao).HasDefaultValueSql("SYSDATETIME()");
                entity.HasOne(e => e.TaiKhoan)
                    .WithMany(e => e.ThongBaos)
                    .HasForeignKey(e => e.MaTaiKhoan)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}
