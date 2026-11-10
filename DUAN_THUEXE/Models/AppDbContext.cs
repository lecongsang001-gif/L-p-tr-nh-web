using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DUAN_THUEXE.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BangGium> BangGia { get; set; }

    public virtual DbSet<ChiTietDonThue> ChiTietDonThues { get; set; }

    public virtual DbSet<DonThueXe> DonThueXes { get; set; }

    public virtual DbSet<HopDong> HopDongs { get; set; }

    public virtual DbSet<HuyDonXe> HuyDonXes { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhuThu> PhuThus { get; set; }

    public virtual DbSet<SuCoDichVu> SuCoDichVus { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    public virtual DbSet<Xe> Xes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_CI_AS");

        modelBuilder.Entity<BangGium>(entity =>
        {
            entity.HasKey(e => e.MaBangGia).HasName("PK__BangGia__5DAC5A68F70AE4E0");

            entity.HasIndex(e => new { e.MaXe, e.ApDungTu, e.ApDungDen }, "IX_BangGia_MaXe_Ngay");

            entity.HasIndex(e => new { e.MaXe, e.ApDungTu }, "IX_BangGia_Xe");

            entity.Property(e => e.GiaTheoNgay).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GiaTheoThang).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GiaTheoTuan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.MaXe)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TienCoc).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaXeNavigation).WithMany(p => p.BangGia)
                .HasForeignKey(d => d.MaXe)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BangGia_Xe");
        });

        modelBuilder.Entity<ChiTietDonThue>(entity =>
        {
            entity.HasKey(e => new { e.MaDon, e.MaXe });

            entity.ToTable("ChiTietDonThue");

            entity.HasIndex(e => e.MaXe, "IX_CT_Xe");

            entity.HasIndex(e => e.MaXe, "IX_ChiTietDonThue_MaXe");

            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaXe)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DonGiaThue).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LyDoPhuThu).HasMaxLength(255);
            entity.Property(e => e.TienPhuThu).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.ChiTietDonThues)
                .HasForeignKey(d => d.MaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CT_Don");

            entity.HasOne(d => d.MaXeNavigation).WithMany(p => p.ChiTietDonThues)
                .HasForeignKey(d => d.MaXe)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CT_Xe");
        });

        modelBuilder.Entity<DonThueXe>(entity =>
        {
            entity.HasKey(e => e.MaDon).HasName("PK__DonThueX__3D89F5688351783B");

            entity.ToTable("DonThueXe");

            entity.HasIndex(e => e.MaKhachHang, "IX_DonThueXe_KhachHang");

            entity.HasIndex(e => e.TrangThai, "IX_DonThueXe_TrangThai");

            entity.HasIndex(e => e.MaKhachHang, "IX_Don_KhachHang");

            entity.HasIndex(e => new { e.NgayNhan, e.NgayTra }, "IX_Don_ThoiGian");

            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CocXe).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.DiaDiemGiaoXe).HasMaxLength(255);
            entity.Property(e => e.DiaDiemTraXe).HasMaxLength(255);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LyDoTuChoi).HasMaxLength(500);
            entity.Property(e => e.MaKhachHang)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayDat).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.SdtLienHe)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chờ xác nhận");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.DonThueXes)
                .HasForeignKey(d => d.MaKhachHang)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Don_KhachHang");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.DonThueXes)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_Don_NhanVien");
        });

        modelBuilder.Entity<HopDong>(entity =>
        {
            entity.HasKey(e => e.MaHopDong).HasName("PK__HopDong__36DD434253E7A3B8");

            entity.ToTable("HopDong");

            entity.HasIndex(e => e.MaDon, "UQ__HopDong__3D89F569BB3FE082").IsUnique();

            entity.Property(e => e.MaHopDong)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayLap).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.TinhTrangGiao).HasMaxLength(500);
            entity.Property(e => e.TinhTrangTra).HasMaxLength(500);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Chờ ký");

            entity.HasOne(d => d.MaDonNavigation).WithOne(p => p.HopDong)
                .HasForeignKey<HopDong>(d => d.MaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HopDong_Don");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.HopDongs)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_HopDong_NV");
        });

        modelBuilder.Entity<HuyDonXe>(entity =>
        {
            entity.HasKey(e => e.MaHuyDon).HasName("PK__HuyDonXe__BFA1AA1AA546B143");

            entity.ToTable("HuyDonXe");

            entity.HasIndex(e => e.MaDon, "UQ__HuyDonXe__3D89F569C3E63618").IsUnique();

            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayHuy).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TienDaThanhToan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TienHoanTra).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TienPhatHuy).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThaiHuy)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ xử lý");

            entity.HasOne(d => d.MaDonNavigation).WithOne(p => p.HuyDonXe)
                .HasForeignKey<HuyDonXe>(d => d.MaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Huy_Don");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.HuyDonXes)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_Huy_NV");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKhachHang).HasName("PK__KhachHan__88D2F0E5F5B2FD12");

            entity.ToTable("KhachHang");

            entity.HasIndex(e => e.Cccd, "UQ__KhachHan__A955A0AA34817618").IsUnique();

            entity.HasIndex(e => e.Sdt, "UQ__KhachHan__CA1930A5160A3341").IsUnique();

            entity.HasIndex(e => e.MaTaiKhoan, "UX_KhachHang_MaTaiKhoan")
                .IsUnique()
                .HasFilter("([MaTaiKhoan] IS NOT NULL)");

            entity.Property(e => e.MaKhachHang)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CapDoVip)
                .HasMaxLength(30)
                .HasDefaultValue("Thường")
                .HasColumnName("CapDoVIP");
            entity.Property(e => e.Cccd)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CCCD");
            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gplx)
                .HasDefaultValue(false)
                .HasColumnName("GPLX");
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithOne(p => p.KhachHang)
                .HasForeignKey<KhachHang>(d => d.MaTaiKhoan)
                .HasConstraintName("FK_KhachHang_TaiKhoan");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien).HasName("PK__NhanVien__77B2CA47123E0D23");

            entity.ToTable("NhanVien");

            entity.HasIndex(e => e.MaTaiKhoan, "UX_NhanVien_MaTaiKhoan")
                .IsUnique()
                .HasFilter("([MaTaiKhoan] IS NOT NULL)");

            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ChucVu).HasMaxLength(50);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Đang làm việc");

            entity.HasOne(d => d.MaTaiKhoanNavigation).WithOne(p => p.NhanVien)
                .HasForeignKey<NhanVien>(d => d.MaTaiKhoan)
                .HasConstraintName("FK_NhanVien_TaiKhoan");
        });

        modelBuilder.Entity<PhuThu>(entity =>
        {
            entity.HasKey(e => e.MaPhuThu).HasName("PK__PhuThu__FD0E3BFAEDA595F5");

            entity.ToTable("PhuThu");

            entity.Property(e => e.MaPhuThu)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LoaiPhuThu).HasMaxLength(100);
            entity.Property(e => e.LyDo).HasMaxLength(500);
            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaNhanVien)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaSuCo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayGhiNhan).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Chưa thu");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.PhuThus)
                .HasForeignKey(d => d.MaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PT_Don");

            entity.HasOne(d => d.MaNhanVienNavigation).WithMany(p => p.PhuThus)
                .HasForeignKey(d => d.MaNhanVien)
                .HasConstraintName("FK_PT_NV");

            entity.HasOne(d => d.MaSuCoNavigation).WithMany(p => p.PhuThus)
                .HasForeignKey(d => d.MaSuCo)
                .HasConstraintName("FK_PT_SuCo");
        });

        modelBuilder.Entity<SuCoDichVu>(entity =>
        {
            entity.HasKey(e => e.MaSuCo).HasName("PK__SuCoDich__A69DF79F58FFCF4C");

            entity.ToTable("SuCoDichVu");

            entity.Property(e => e.MaSuCo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ChiPhiPhatSinh).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LoaiSuCo).HasMaxLength(100);
            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaXe)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.NgayGhiNhan).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.SuCoDichVus)
                .HasForeignKey(d => d.MaDon)
                .HasConstraintName("FK_SuCo_Don");

            entity.HasOne(d => d.MaXeNavigation).WithMany(p => p.SuCoDichVus)
                .HasForeignKey(d => d.MaXe)
                .HasConstraintName("FK_SuCo_Xe");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaTaiKhoan).HasName("PK__TaiKhoan__AD7C6529FD31FB5F");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ__TaiKhoan__55F68FC0A99C60E7").IsUnique();

            entity.Property(e => e.MaVaiTro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MatKhau).HasMaxLength(100);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.MaVaiTro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaiKhoan_VaiTro");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.MaThanhToan).HasName("PK__ThanhToa__D4B258444F732D04");

            entity.ToTable("ThanhToan");

            entity.HasIndex(e => e.MaDon, "IX_TT_Don");

            entity.HasIndex(e => e.MaDon, "IX_ThanhToan_MaDon");

            entity.Property(e => e.MaThanhToan)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.LoaiGiaoDich)
                .HasMaxLength(20)
                .HasDefaultValue("Thanh toán");
            entity.Property(e => e.MaDon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MaGiaoDichNganHang)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhuongThuc).HasMaxLength(50);
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TienCoc).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(30)
                .HasDefaultValue("Chưa thanh toán");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.MaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TT_Don");
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro).HasName("PK__VaiTro__C24C41CF728ADB9B");

            entity.ToTable("VaiTro");

            entity.HasIndex(e => e.TenVaiTro, "UQ__VaiTro__1DA5581450D2E03E").IsUnique();

            entity.Property(e => e.MaVaiTro)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenVaiTro).HasMaxLength(50);
        });

        modelBuilder.Entity<Xe>(entity =>
        {
            entity.HasKey(e => e.MaXe).HasName("PK__Xe__272520CD8D737B14");

            entity.ToTable("Xe");

            entity.HasIndex(e => e.BienSo, "UQ__Xe__F7052EB643DF6372").IsUnique();

            entity.Property(e => e.MaXe)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BienSo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.HinhAnh).HasMaxLength(255);
            entity.Property(e => e.LoaiXeMay).HasMaxLength(50);
            entity.Property(e => e.MauSac).HasMaxLength(50);
            entity.Property(e => e.MoTa).HasMaxLength(500);
            entity.Property(e => e.TenHang).HasMaxLength(50);
            entity.Property(e => e.TenXe).HasMaxLength(100);
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Sẵn sàng");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
