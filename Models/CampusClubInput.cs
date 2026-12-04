using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CampusDirectory.Api.Models;

public sealed class CampusClubInput
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [Required, StringLength(60)]
    public required string Category { get; init; }

    [Required, StringLength(120)]
    public required string MeetingLocation { get; init; }

    [JsonRequired]
    public bool IsAcceptingMembers { get; init; }

    internal CampusClub ToEntity() => new()
    {
        Name = Name,
        Category = Category,
        MeetingLocation = MeetingLocation,
        IsAcceptingMembers = IsAcceptingMembers,
    };

    internal void ApplyTo(CampusClub entity)
    {
        entity.Name = Name;
        entity.Category = Category;
        entity.MeetingLocation = MeetingLocation;
        entity.IsAcceptingMembers = IsAcceptingMembers;
    }
}
