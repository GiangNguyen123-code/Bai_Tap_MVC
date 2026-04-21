using Microsoft.EntityFrameworkCore;
using QuanLyHocTap.Models;

namespace QuanLyHocTap.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<KhoaHoc> KhoaHocs { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<GiaoVien> GiaoViens { get; set; }
        public DbSet<LopHocPhan> LopHocPhans { get; set; }
        public DbSet<DangKyLopHoc> DangKyLopHocs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}