using Microsoft.EntityFrameworkCore;
using TimescaleAPI.Domain.Models;

namespace TimescaleAPI.Infrastructure.Data.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ProcessingResult> Results { get; set; }
        public DbSet<RecordValue> Values { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RecordValue>()
                .HasOne(v => v.ProcessingResult)
                .WithMany(r => r.RecordValues)
                .HasForeignKey(v => v.FileName)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
