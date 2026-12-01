using GymTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutSet> WorkoutSets => Set<WorkoutSet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkoutSet>()
            .Property(s => s.Weight)
            .HasPrecision(6, 2);

        modelBuilder.Entity<WorkoutSet>()
            .HasOne(s => s.Workout)
            .WithMany(w => w.Sets)
            .HasForeignKey(s => s.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}