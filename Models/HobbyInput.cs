using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CampusDirectory.Api.Models;

public sealed class HobbyInput
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [Required, StringLength(60)]
    public required string Category { get; init; }

    [JsonRequired, Range(0, 168)]
    public int HoursPerWeek { get; init; }

    [JsonRequired]
    public bool IsIndoor { get; init; }

    internal Hobby ToEntity() => new()
    {
        Name = Name,
        Category = Category,
        HoursPerWeek = HoursPerWeek,
        IsIndoor = IsIndoor,
    };

    internal void ApplyTo(Hobby entity)
    {
        entity.Name = Name;
        entity.Category = Category;
        entity.HoursPerWeek = HoursPerWeek;
        entity.IsIndoor = IsIndoor;
    }
}
