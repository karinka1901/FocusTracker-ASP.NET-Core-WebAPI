using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FocusTracker.Domain.Data;

public class FocusTrackerDbContext(DbContextOptions<FocusTrackerDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<FocusSession> FocusSessions { get; set; }

    //Progression
    public DbSet<UserProgress> UserProgress { get; set; }
    public DbSet<Blueprint> Blueprints { get; set; }
    public DbSet<UserBlueprint> UserBlueprints { get; set; }
    public DbSet<BuiltItem> BuiltItems { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FocusTrackerDbContext).Assembly);

        modelBuilder.Entity<UserBlueprint>()
            .HasIndex(ud => new { ud.UserId, ud.BlueprintId })
            .IsUnique();
    }
}
