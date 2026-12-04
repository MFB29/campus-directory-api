using CampusDirectory.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CampusDirectory.Api.Migrations;

[DbContext(typeof(CampusDirectoryContext))]
[Migration("20261204200000_InitialCampusDirectory")]
public sealed class InitialCampusDirectory : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BreakfastFoods",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Category = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                IsVegetarian = table.Column<bool>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                PrepMinutes = table.Column<int>(type: "INTEGER", nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_BreakfastFoods", item => item.Id));

        migrationBuilder.CreateTable(
            name: "CampusClubs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Category = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                IsAcceptingMembers = table.Column<bool>(type: "INTEGER", nullable: false),
                MeetingLocation = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_CampusClubs", item => item.Id));

        migrationBuilder.CreateTable(
            name: "Hobbies",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Category = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                HoursPerWeek = table.Column<int>(type: "INTEGER", nullable: false),
                IsIndoor = table.Column<bool>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Hobbies", item => item.Id));

        migrationBuilder.CreateTable(
            name: "TeamMembers",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Birthdate = table.Column<DateTime>(type: "TEXT", nullable: false),
                CollegeProgram = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                FullName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                YearInProgram = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_TeamMembers", item => item.Id));

        DemoData.AddTo(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "BreakfastFoods");
        migrationBuilder.DropTable(name: "CampusClubs");
        migrationBuilder.DropTable(name: "Hobbies");
        migrationBuilder.DropTable(name: "TeamMembers");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.15");

        modelBuilder.Entity("CampusDirectory.Api.Models.BreakfastFood", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<string>("Category").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.Property<bool>("IsVegetarian").HasColumnType("INTEGER");
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            entity.Property<int>("PrepMinutes").HasColumnType("INTEGER");

            entity.HasKey("Id");
            entity.ToTable("BreakfastFoods");
        });

        modelBuilder.Entity("CampusDirectory.Api.Models.CampusClub", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<string>("Category").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.Property<bool>("IsAcceptingMembers").HasColumnType("INTEGER");
            entity.Property<string>("MeetingLocation").IsRequired().HasMaxLength(120).HasColumnType("TEXT");
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.ToTable("CampusClubs");
        });

        modelBuilder.Entity("CampusDirectory.Api.Models.Hobby", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<string>("Category").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.Property<int>("HoursPerWeek").HasColumnType("INTEGER");
            entity.Property<bool>("IsIndoor").HasColumnType("INTEGER");
            entity.Property<string>("Name").IsRequired().HasMaxLength(100).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.ToTable("Hobbies");
        });

        modelBuilder.Entity("CampusDirectory.Api.Models.TeamMember", entity =>
        {
            entity.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            entity.Property<DateTime>("Birthdate").HasColumnType("TEXT");
            entity.Property<string>("CollegeProgram").IsRequired().HasMaxLength(120).HasColumnType("TEXT");
            entity.Property<string>("FullName").IsRequired().HasMaxLength(120).HasColumnType("TEXT");
            entity.Property<string>("YearInProgram").IsRequired().HasMaxLength(20).HasColumnType("TEXT");

            entity.HasKey("Id");
            entity.ToTable("TeamMembers");
        });
    }
}
