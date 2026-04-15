using Microsoft.EntityFrameworkCore;
namespace NHAP_CF.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<MonHoc> MonHocs { get; set; }

        public DbSet<SV_MH> SV_MHs { get; set; }
    }
}
