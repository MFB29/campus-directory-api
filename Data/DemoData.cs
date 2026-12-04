using Microsoft.EntityFrameworkCore.Migrations;

namespace CampusDirectory.Api.Data;

internal static class DemoData
{
    internal static void AddTo(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "BreakfastFoods",
            columns: new[] { "Id", "Name", "Category", "PrepMinutes", "IsVegetarian" },
            values: new object[,]
            {
                { 1, "Greek yogurt parfait", "Yogurt", 5, true },
                { 2, "Blueberry oatmeal", "Oats", 10, true },
                { 3, "Bacon and egg sandwich", "Sandwich", 15, false },
                { 4, "Avocado toast", "Toast", 8, true },
                { 5, "Banana pancakes", "Pancakes", 20, true },
                { 6, "Sausage biscuit", "Sandwich", 12, false },
            });

        migrationBuilder.InsertData(
            table: "CampusClubs",
            columns: new[] { "Id", "Name", "Category", "MeetingLocation", "IsAcceptingMembers" },
            values: new object[,]
            {
                { 1, "Robotics Club", "Technology", "Engineering Lab", true },
                { 2, "Photography Club", "Arts", "Media Studio", true },
                { 3, "Campus Garden", "Service", "South Green", true },
                { 4, "Debate Society", "Academic", "Library Room 210", false },
                { 5, "Running Club", "Fitness", "Recreation Center", true },
                { 6, "Game Design Club", "Technology", "Innovation Lab", true },
            });

        migrationBuilder.InsertData(
            table: "Hobbies",
            columns: new[] { "Id", "Name", "Category", "HoursPerWeek", "IsIndoor" },
            values: new object[,]
            {
                { 1, "Photography", "Creative", 4, false },
                { 2, "Chess", "Games", 3, true },
                { 3, "Hiking", "Outdoors", 5, false },
                { 4, "Woodworking", "Craft", 2, true },
                { 5, "Gaming", "Games", 4, true },
                { 6, "Cycling", "Fitness", 6, false },
            });

        migrationBuilder.InsertData(
            table: "TeamMembers",
            columns: new[] { "Id", "FullName", "Birthdate", "CollegeProgram", "YearInProgram" },
            values: new object[,]
            {
                { 1, "Alex Rivera", new DateTime(2006, 4, 12), "Information Technology", "Freshman" },
                { 2, "Jordan Lee", new DateTime(2005, 8, 21), "Computer Science", "Sophomore" },
                { 3, "Sam Patel", new DateTime(2005, 1, 8), "Digital Media", "Junior" },
                { 4, "Casey Morgan", new DateTime(2004, 10, 3), "Cybersecurity", "Senior" },
                { 5, "Taylor Brooks", new DateTime(2005, 7, 24), "Business Analytics", "Sophomore" },
                { 6, "Jamie Chen", new DateTime(2003, 9, 15), "Information Systems", "Graduate" },
            });
    }
}
