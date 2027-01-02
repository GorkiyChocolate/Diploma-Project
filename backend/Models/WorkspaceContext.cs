using Microsoft.EntityFrameworkCore;

namespace backend.Models;

public partial class DevInitContext
{
    public DbSet<Download> Downloads => Set<Download>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<Configuration> Configurations => Set<Configuration>();
    public DbSet<ConfigurationVersion> ConfigurationVersions => Set<ConfigurationVersion>();

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Download>().HasOne<Service>().WithMany().HasForeignKey(d => d.ServiceId);
        modelBuilder.Entity<Download>().HasIndex(d => new { d.ServiceId, d.CreatedAt });
        modelBuilder.Entity<Membership>().HasKey(m => new { m.TeamId, m.UserId });
        modelBuilder.Entity<Team>().HasMany(t => t.Members).WithOne().HasForeignKey(m => m.TeamId);
        modelBuilder.Entity<Invitation>().HasOne<Team>().WithMany().HasForeignKey(i => i.TeamId);
        modelBuilder.Entity<Invitation>().HasOne<User>().WithMany().HasForeignKey(i => i.UserId);
        modelBuilder.Entity<Configuration>().HasOne<User>().WithMany().HasForeignKey(c => c.UserId);
        modelBuilder.Entity<Configuration>().ToTable(t => t.HasCheckConstraint(
            "configuration_owner", "num_nonnulls(user_id, team_id) = 1"));
        modelBuilder.Entity<ConfigurationVersion>().HasIndex(v => new { v.ConfigurationId, v.Number }).IsUnique();
    }
}
