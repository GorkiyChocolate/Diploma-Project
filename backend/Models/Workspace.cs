using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("downloads")]
public class Download : Identity, CreatedTimeStamp
{
    [Column("id")] public Guid Id { get; set; }
    [Column("service_id")] public Guid ServiceId { get; set; }
    [Column("created_at")] public DateTimeOffset CreatedAt { get; set; }
}

[Table("teams")]
public class Team : Identity, CreatedTimeStamp
{
    [Column("id")] public Guid Id { get; set; }
    [Column("name"), MaxLength(100)] public required string Name { get; set; }
    [Column("created_at")] public DateTimeOffset CreatedAt { get; set; }
    public ICollection<Membership> Members { get; set; } = new List<Membership>();
}

[Table("memberships")]
public class Membership
{
    [Column("team_id")] public Guid TeamId { get; set; }
    [Column("user_id")] public Guid UserId { get; set; }
    [Column("owner")] public bool Owner { get; set; }
    public User User { get; set; } = null!;
}

[Table("invitations")]
public class Invitation : Identity
{
    [Column("id")] public Guid Id { get; set; }
    [Column("team_id")] public Guid TeamId { get; set; }
    [Column("user_id")] public Guid UserId { get; set; }
    [Column("expires_at")] public DateTimeOffset ExpiresAt { get; set; }
}

[Table("configurations")]
public class Configuration : Identity, CreatedTimeStamp
{
    [Column("id")] public Guid Id { get; set; }
    [Column("name"), MaxLength(100)] public required string Name { get; set; }
    [Column("user_id")] public Guid? UserId { get; set; }
    [Column("team_id")] public Guid? TeamId { get; set; }
    [Column("created_at")] public DateTimeOffset CreatedAt { get; set; }
    public Team? Team { get; set; }
    public ICollection<ConfigurationVersion> Versions { get; set; } = new List<ConfigurationVersion>();
}

[Table("configuration_versions")]
public class ConfigurationVersion : Identity, CreatedTimeStamp
{
    [Column("id")] public Guid Id { get; set; }
    [Column("configuration_id")] public Guid ConfigurationId { get; set; }
    [Column("number")] public int Number { get; set; }
    [Column("content")] public required string Content { get; set; }
    [Column("created_at")] public DateTimeOffset CreatedAt { get; set; }
}
