using HabbitGalaxy.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HabbitGalaxy.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Habbit> Habbits => Set<Habbit>();

    public DbSet<HabbitCheck> HabbitChecks => Set<HabbitCheck>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Habbit>(entity =>
        {
            entity.ToTable("habbits");
            entity.HasKey(h => h.Id);
            entity.Property(h => h.Id).ValueGeneratedOnAdd();
            entity.Property(h => h.Description).IsRequired().HasMaxLength(500);
            entity.Property(h => h.DaysToCheck).HasColumnName("days_to_check");
        });

        modelBuilder.Entity<HabbitCheck>(entity =>
        {
            entity.ToTable("habbit_checks");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.HabbitId).HasColumnName("habbit_id");
            entity.Property(c => c.IsSuccess).HasColumnName("is_success");
            entity.Property(c => c.CheckTime).HasColumnName("check_time");

            entity.HasOne(c => c.Habbit)
                .WithMany(h => h.Checks)
                .HasForeignKey(c => c.HabbitId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
