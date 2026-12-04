using CampusDirectory.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusDirectory.Api.Data;

internal static class DemoData
{
    // Seed the schema once. Deleting a sample through the API stays effective on restart.
    internal static void Seed(DbContext database, bool schemaCreated)
    {
        if (!schemaCreated)
        {
            return;
        }

        AddSamples(database);
        database.SaveChanges();
    }

    internal static async Task SeedAsync(
        DbContext database, bool schemaCreated, CancellationToken cancellationToken)
    {
        if (!schemaCreated)
        {
            return;
        }

        AddSamples(database);
        await database.SaveChangesAsync(cancellationToken);
    }

    private static void AddSamples(DbContext database)
    {
        database.AddRange(
            new TeamMember { FullName = "Alex Rivera", Birthdate = new(2006, 4, 12), CollegeProgram = "Information Technology", YearInProgram = YearInProgram.Freshman },
            new TeamMember { FullName = "Jordan Lee", Birthdate = new(2005, 8, 21), CollegeProgram = "Computer Science", YearInProgram = YearInProgram.Sophomore },
            new TeamMember { FullName = "Sam Patel", Birthdate = new(2005, 1, 8), CollegeProgram = "Digital Media", YearInProgram = YearInProgram.Junior },
            new TeamMember { FullName = "Casey Morgan", Birthdate = new(2004, 10, 3), CollegeProgram = "Cybersecurity", YearInProgram = YearInProgram.Senior },
            new TeamMember { FullName = "Taylor Brooks", Birthdate = new(2005, 7, 24), CollegeProgram = "Business Analytics", YearInProgram = YearInProgram.Sophomore },
            new TeamMember { FullName = "Jamie Chen", Birthdate = new(2003, 9, 15), CollegeProgram = "Information Systems", YearInProgram = YearInProgram.Graduate });

        database.AddRange(
            new Hobby { Name = "Photography", Category = "Creative", HoursPerWeek = 4, IsIndoor = false },
            new Hobby { Name = "Chess", Category = "Games", HoursPerWeek = 3, IsIndoor = true },
            new Hobby { Name = "Hiking", Category = "Outdoors", HoursPerWeek = 5, IsIndoor = false },
            new Hobby { Name = "Woodworking", Category = "Craft", HoursPerWeek = 2, IsIndoor = true },
            new Hobby { Name = "Gaming", Category = "Games", HoursPerWeek = 4, IsIndoor = true },
            new Hobby { Name = "Cycling", Category = "Fitness", HoursPerWeek = 6, IsIndoor = false });

        database.AddRange(
            new BreakfastFood { Name = "Greek yogurt parfait", Category = "Yogurt", PrepMinutes = 5, IsVegetarian = true },
            new BreakfastFood { Name = "Blueberry oatmeal", Category = "Oats", PrepMinutes = 10, IsVegetarian = true },
            new BreakfastFood { Name = "Bacon and egg sandwich", Category = "Sandwich", PrepMinutes = 15, IsVegetarian = false },
            new BreakfastFood { Name = "Avocado toast", Category = "Toast", PrepMinutes = 8, IsVegetarian = true },
            new BreakfastFood { Name = "Banana pancakes", Category = "Pancakes", PrepMinutes = 20, IsVegetarian = true },
            new BreakfastFood { Name = "Sausage biscuit", Category = "Sandwich", PrepMinutes = 12, IsVegetarian = false });

        database.AddRange(
            new CampusClub { Name = "Robotics Club", Category = "Technology", MeetingLocation = "Engineering Lab", IsAcceptingMembers = true },
            new CampusClub { Name = "Photography Club", Category = "Arts", MeetingLocation = "Media Studio", IsAcceptingMembers = true },
            new CampusClub { Name = "Campus Garden", Category = "Service", MeetingLocation = "South Green", IsAcceptingMembers = true },
            new CampusClub { Name = "Debate Society", Category = "Academic", MeetingLocation = "Library Room 210", IsAcceptingMembers = false },
            new CampusClub { Name = "Running Club", Category = "Fitness", MeetingLocation = "Recreation Center", IsAcceptingMembers = true },
            new CampusClub { Name = "Game Design Club", Category = "Technology", MeetingLocation = "Innovation Lab", IsAcceptingMembers = true });
    }
}
