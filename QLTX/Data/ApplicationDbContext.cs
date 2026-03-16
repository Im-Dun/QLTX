using Microsoft.EntityFrameworkCore;
using QLTX.Models;

namespace QLTX.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<LoaiXe> LoaiXes { get; set; }
        public DbSet<Xe> Xes { get; set; }
        public DbSet<HopDongThue> HopDongThues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.HasKey(e => e.MaNguoiDung);

                entity.Property(e => e.TenDangNhap)
                    .IsRequired()
                    .HasMaxLength(50);

                // MatKhau lưu HASH (tương đương PasswordHash trước đây)
                entity.Property(e => e.MatKhau)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.HoTen)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.SDT)
                    .HasMaxLength(20);

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.CCCD)
                    .HasMaxLength(20);

                entity.Property(e => e.GiayPhepLaiXe)
                    .HasMaxLength(50);

                entity.Property(e => e.VaiTro)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.HasIndex(e => e.TenDangNhap).IsUnique();
            });

            modelBuilder.Entity<LoaiXe>(entity =>
            {
                entity.HasKey(e => e.MaLoaiXe);

                entity.Property(e => e.TenLoai)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.MoTa)
                    .HasMaxLength(500);

                entity.HasIndex(e => e.TenLoai).IsUnique();
            });

            modelBuilder.Entity<Xe>(entity =>
            {
                entity.HasKey(e => e.MaXe);

                entity.Property(e => e.BienSoXe)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.TenXe)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Hang)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.MauSac)
                    .HasMaxLength(50);

                entity.Property(e => e.GiaThueNgay)
                    .HasColumnType("decimal(18,2)");

                entity.Property(e => e.TrangThai)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(e => e.HinhAnh)
                    .HasMaxLength(500);

                entity.HasIndex(e => e.BienSoXe).IsUnique();
            });

            modelBuilder.Entity<HopDongThue>(entity =>
            {
                entity.HasKey(e => e.MaHopDong);

                entity.Property(e => e.TrangThai)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                entity.Property(e => e.TongTien)
                    .HasColumnType("decimal(18,2)");

                entity.HasIndex(e => new { e.MaXe, e.NgayThue, e.NgayTra });
            });
        }
    }
}
