using DoAn1_QLThuCung.Models;
using Microsoft.EntityFrameworkCore;

namespace DoAn1_QLThuCung.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();

        public DbSet<DanhMuc> DanhMucs => Set<DanhMuc>();

        public DbSet<SanPham> SanPhams => Set<SanPham>();

        public DbSet<GioHang> GioHangs => Set<GioHang>();

        public DbSet<ChiTietGioHang> ChiTietGioHangs => Set<ChiTietGioHang>();

        public DbSet<DonHang> DonHangs => Set<DonHang>();

        public DbSet<ChiTietDonHang> ChiTietDonHangs => Set<ChiTietDonHang>();

        public DbSet<DichVu> DichVus => Set<DichVu>();

        public DbSet<ThuCung> ThuCungs => Set<ThuCung>();

        public DbSet<LichHen> LichHens => Set<LichHen>();

        public DbSet<ChiTietLichHen> ChiTietLichHens => Set<ChiTietLichHen>();

        public DbSet<NhaCungCap> NhaCungCaps => Set<NhaCungCap>();

        public DbSet<PhieuNhap> PhieuNhaps => Set<PhieuNhap>();

        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps => Set<ChiTietPhieuNhap>();

        public DbSet<LienHe> LienHes => Set<LienHe>();

        public DbSet<HoaDonDichVu> HoaDonDichVus => Set<HoaDonDichVu>();

        public DbSet<ChiTietHoaDonDichVu> ChiTietHoaDonDichVus => Set<ChiTietHoaDonDichVu>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.TenDangNhap)
                .IsUnique();

            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<TaiKhoan>()
                .HasIndex(x => x.SoDienThoai)
                .IsUnique();

            modelBuilder.Entity<SanPham>()
                .HasIndex(x => x.MaSanPham)
                .IsUnique();

            modelBuilder.Entity<DichVu>()
                .HasIndex(x => x.MaDichVu)
                .IsUnique();

            modelBuilder.Entity<DonHang>()
                .HasIndex(x => x.MaDonHang)
                .IsUnique();

            modelBuilder.Entity<LichHen>()
                .HasIndex(x => x.MaLichHen)
                .IsUnique();

            modelBuilder.Entity<NhaCungCap>()
                .HasIndex(x => x.MaNhaCungCap)
                .IsUnique();

            modelBuilder.Entity<PhieuNhap>()
                .HasIndex(x => x.MaPhieuNhap)
                .IsUnique();

            modelBuilder.Entity<HoaDonDichVu>()
                .HasIndex(x => x.MaHoaDon)
                .IsUnique();

            modelBuilder.Entity<TaiKhoan>()
                .HasOne(x => x.GioHang)
                .WithOne(x => x.TaiKhoan)
                .HasForeignKey<GioHang>(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietGioHang>()
                .HasIndex(x => new { x.GioHangId, x.SanPhamId })
                .IsUnique();

            modelBuilder.Entity<SanPham>()
                .HasOne(x => x.DanhMuc)
                .WithMany(x => x.SanPhams)
                .HasForeignKey(x => x.DanhMucId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietGioHang>()
                .HasOne(x => x.GioHang)
                .WithMany(x => x.ChiTietGioHangs)
                .HasForeignKey(x => x.GioHangId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietGioHang>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.ChiTietGioHangs)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DonHang>()
                .HasOne(x => x.TaiKhoan)
                .WithMany(x => x.DonHangs)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(x => x.DonHang)
                .WithMany(x => x.ChiTietDonHangs)
                .HasForeignKey(x => x.DonHangId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.ChiTietDonHangs)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ThuCung>()
                .HasOne(x => x.TaiKhoan)
                .WithMany(x => x.ThuCungs)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LichHen>()
                .HasOne(x => x.KhachHang)
                .WithMany(x => x.LichHenKhachHangs)
                .HasForeignKey(x => x.TaiKhoanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LichHen>()
                .HasOne(x => x.NhanVienPhuTrach)
                .WithMany(x => x.LichHenPhuTrachs)
                .HasForeignKey(x => x.NhanVienPhuTrachId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LichHen>()
                .HasOne(x => x.ThuCung)
                .WithMany(x => x.LichHens)
                .HasForeignKey(x => x.ThuCungId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietLichHen>()
                .HasIndex(x => new { x.LichHenId, x.DichVuId })
                .IsUnique();

            modelBuilder.Entity<ChiTietLichHen>()
                .HasOne(x => x.LichHen)
                .WithMany(x => x.ChiTietLichHens)
                .HasForeignKey(x => x.LichHenId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietLichHen>()
                .HasOne(x => x.DichVu)
                .WithMany(x => x.ChiTietLichHens)
                .HasForeignKey(x => x.DichVuId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(x => x.NhaCungCap)
                .WithMany(x => x.PhieuNhaps)
                .HasForeignKey(x => x.NhaCungCapId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(x => x.NhanVien)
                .WithMany(x => x.PhieuNhapNhanViens)
                .HasForeignKey(x => x.NhanVienId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(x => x.PhieuNhap)
                .WithMany(x => x.ChiTietPhieuNhaps)
                .HasForeignKey(x => x.PhieuNhapId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(x => x.SanPham)
                .WithMany(x => x.ChiTietPhieuNhaps)
                .HasForeignKey(x => x.SanPhamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDonDichVu>()
                .HasOne(x => x.LichHen)
                .WithOne(x => x.HoaDonDichVu)
                .HasForeignKey<HoaDonDichVu>(x => x.LichHenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDonDichVu>()
                .HasOne(x => x.NhanVien)
                .WithMany(x => x.HoaDonDichVuNhanViens)
                .HasForeignKey(x => x.NhanVienId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietHoaDonDichVu>()
                .HasOne(x => x.HoaDonDichVu)
                .WithMany(x => x.ChiTietHoaDonDichVus)
                .HasForeignKey(x => x.HoaDonDichVuId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietHoaDonDichVu>()
                .HasOne(x => x.DichVu)
                .WithMany(x => x.ChiTietHoaDonDichVus)
                .HasForeignKey(x => x.DichVuId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
