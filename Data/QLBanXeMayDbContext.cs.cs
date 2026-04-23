using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanXeMay.Data
{
    public class QLBanXeMayDbContext : DbContext
    {
        public DbSet<LoaiXe> LoaiXe { get; set; }
        public DbSet<HangXe> HangXe { get; set; }
        public DbSet<XeMay> XeMay { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLBanXeMayConnection"].ConnectionString);

        }
    }
}
