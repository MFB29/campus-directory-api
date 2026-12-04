using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CampusDirectory.Api.Models;

public sealed class TeamMemberInput
{
    [Required, StringLength(120)]
    public required string FullName { get; init; }

    [JsonRequired]
    public DateTime Birthdate { get; init; }

    [Required, StringLength(120)]
    public required string CollegeProgram { get; init; }

    [JsonRequired]
    public YearInProgram YearInProgram { get; init; }

    internal TeamMember ToEntity() => new()
    {
        FullName = FullName,
        Birthdate = Birthdate,
        CollegeProgram = CollegeProgram,
        YearInProgram = YearInProgram,
    };

    internal void ApplyTo(TeamMember entity)
    {
        entity.FullName = FullName;
        entity.Birthdate = Birthdate;
        entity.CollegeProgram = CollegeProgram;
        entity.YearInProgram = YearInProgram;
    }
}
