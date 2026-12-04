using CampusDirectory.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CampusDirectory.Api.Migrations;

[DbContext(typeof(CampusDirectoryContext))]
internal sealed class CampusDirectoryContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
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
