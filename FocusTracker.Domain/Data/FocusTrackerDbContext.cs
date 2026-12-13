using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Domain.Data;

public class FocusTrackerDbContext(DbContextOptions<FocusTrackerDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<FocusSession> FocusSessions { get; set; }

    //Progression
    public DbSet<UserProgress> UserProgress { get; set; }
    public DbSet<Decoration> Decorations { get; set; }
    public DbSet<UserDecoration> UserDecorations { get; set; }
    //public DbSet<Achievment> Achievments { get; set; }
    //public DbSet<UserAchievement> UserAchievements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FocusTrackerDbContext).Assembly);

        modelBuilder.Entity<UserDecoration>()
            .HasIndex(ud => new { ud.UserId, ud.DecorationId })
            .IsUnique();
    }
}
