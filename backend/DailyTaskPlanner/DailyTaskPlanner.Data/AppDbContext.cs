using DailyTaskPlanner.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DailyTaskPlanner.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<DailyTask> DailyTasks => Set<DailyTask>();
    public DbSet<SharedTask> SharedTasks => Set<SharedTask>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AIChatHistory> AIChatHistory => Set<AIChatHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<DailyTask>()
            .HasOne(t => t.User)
            .WithMany(u => u.OwnedTasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SharedTask>(e =>
        {
            e.HasKey(st => new { st.DailyTaskId, st.FriendId });

            e.HasOne(st => st.DailyTask)
                .WithMany(t => t.SharedWith)
                .HasForeignKey(st => st.DailyTaskId);

            e.HasOne(st => st.User)
                .WithMany(u => u.TasksSharedByMe)
                .HasForeignKey(st => st.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(st => st.Friend)
                .WithMany(u => u.TasksSharedWithMe)
                .HasForeignKey(st => st.FriendId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}