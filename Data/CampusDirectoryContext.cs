using CampusDirectory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusDirectory.Api.Data;

public sealed class CampusDirectoryContext(DbContextOptions<CampusDirectoryContext> options)
    : DbContext(options)
{
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<BreakfastFood> BreakfastFoods => Set<BreakfastFood>();
    public DbSet<CampusClub> CampusClubs => Set<CampusClub>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeamMember>()
            .Property(member => member.YearInProgram)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
