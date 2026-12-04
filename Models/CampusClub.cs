using System.ComponentModel.DataAnnotations;

namespace CampusDirectory.Api.Models;

public sealed class CampusClub
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    [Required, MaxLength(60)]
    public required string Category { get; set; }

    [Required, MaxLength(120)]
    public required string MeetingLocation { get; set; }

    public bool IsAcceptingMembers { get; set; }
}
