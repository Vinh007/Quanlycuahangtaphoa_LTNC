using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;


namespace DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<HoaDonNhap> HoaDonNhaps { get; set; }
        public DbSet<ChiTietHoaDonNhap> ChiTietHoaDonNhaps { get; set; }
        public DbSet<HoaDonBan> HoaDonBans { get; set; }
        public DbSet<ChiTietHoaDonBan> ChiTietHoaDonBans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình cho SanPham
            modelBuilder.Entity<SanPham>().Property(p => p.GiaBan).HasPrecision(18, 2);
            modelBuilder.Entity<SanPham>().Property(p => p.GiaNhap).HasPrecision(18, 2);

            // Cấu hình cho ChiTietHoaDonBan
            modelBuilder.Entity<ChiTietHoaDonBan>().Property(p => p.DonGia).HasPrecision(18, 2);
            modelBuilder.Entity<ChiTietHoaDonBan>().Property(p => p.ThanhTien).HasPrecision(18, 2);

            // Cấu hình cho ChiTietHoaDonNhap
            modelBuilder.Entity<ChiTietHoaDonNhap>().Property(p => p.DonGia).HasPrecision(18, 2);
            modelBuilder.Entity<ChiTietHoaDonNhap>().Property(p => p.ThanhTien).HasPrecision(18, 2);

            // Cấu hình cho HoaDonBan & HoaDonNhap
            modelBuilder.Entity<HoaDonBan>().Property(p => p.TongTien).HasPrecision(18, 2);
            modelBuilder.Entity<HoaDonNhap>().Property(p => p.TongTien).HasPrecision(18, 2);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Lấy chuỗi kết nối từ App.config
            string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

}
