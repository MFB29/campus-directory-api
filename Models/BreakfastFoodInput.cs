using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CampusDirectory.Api.Models;

public sealed class BreakfastFoodInput
{
    [Required, StringLength(100)]
    public required string Name { get; init; }

    [Required, StringLength(60)]
    public required string Category { get; init; }

    [JsonRequired, Range(0, 1440)]
    public int PrepMinutes { get; init; }

    [JsonRequired]
    public bool IsVegetarian { get; init; }

    internal BreakfastFood ToEntity() => new()
    {
        Name = Name,
        Category = Category,
        PrepMinutes = PrepMinutes,
        IsVegetarian = IsVegetarian,
    };

    internal void ApplyTo(BreakfastFood entity)
    {
        entity.Name = Name;
        entity.Category = Category;
        entity.PrepMinutes = PrepMinutes;
        entity.IsVegetarian = IsVegetarian;
    }
}
