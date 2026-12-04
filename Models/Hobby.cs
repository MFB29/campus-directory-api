using System.ComponentModel.DataAnnotations;

namespace CampusDirectory.Api.Models;

public sealed class Hobby
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    [Required, MaxLength(60)]
    public required string Category { get; set; }

    public int HoursPerWeek { get; set; }

    public bool IsIndoor { get; set; }
}
