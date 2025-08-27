using Microsoft.EntityFrameworkCore;
using AitdDailyReport.Share;

namespace DailyReport.Server.Data
{
    public class DailyReportDbContext : DbContext
    {
        public DailyReportDbContext(DbContextOptions<DailyReportDbContext> options)
            : base(options)
        {
        }

        public DbSet<AitdDailyReport.Share.DailyReport> DailyReports { get; set; }
        public DbSet<AitdDailyReport.Share.WorkItem> WorkItems { get; set; }
        public DbSet<AitdDailyReport.Share.Request> Requests { get; set; }
        public DbSet<WorkCodeOption> WorkCodeOptions { get; set; }
        public DbSet<EmployeeCodeOption> EmployeeCodeOptions { get; set; }
        public DbSet<ProductCodeOption> ProductCodeOptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AitdDailyReport.Share.DailyReport>()
                .HasMany(d => d.WorkItems)
                .WithOne()
                .HasForeignKey(w => w.DailyReportId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
