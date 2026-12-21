using Microsoft.EntityFrameworkCore;

namespace Pulcini.Api.Data;

public class PulciniDbContext(DbContextOptions<PulciniDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<ActivitySchedule> Schedules => Set<ActivitySchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Institution>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Activity>().Property(x => x.Price).HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Activity>()
            .HasOne(x => x.Category)
            .WithMany(x => x.Activities)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Activity>()
            .HasOne(x => x.Institution)
            .WithMany(x => x.Activities)
            .HasForeignKey(x => x.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ActivitySchedule>()
            .HasOne(x => x.Activity)
            .WithMany(x => x.Schedules)
            .HasForeignKey(x => x.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
