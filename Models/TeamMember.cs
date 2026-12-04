using System.ComponentModel.DataAnnotations;

namespace CampusDirectory.Api.Models;

public sealed class TeamMember
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public required string FullName { get; set; }

    public DateTime Birthdate { get; set; }

    [Required, MaxLength(120)]
    public required string CollegeProgram { get; set; }

    public YearInProgram YearInProgram { get; set; }
}
