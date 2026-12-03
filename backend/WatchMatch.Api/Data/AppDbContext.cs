using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Data;

public class AppDbContext : IdentityUserContext<ApplicationUser, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<MovieGroup> MovieGroups => Set<MovieGroup>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<MovieNight> MovieNights => Set<MovieNight>();
    public DbSet<MovieCandidate> MovieCandidates => Set<MovieCandidate>();
    public DbSet<Vote> Votes => Set<Vote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}