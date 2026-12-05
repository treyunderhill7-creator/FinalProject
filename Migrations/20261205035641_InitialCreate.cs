using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject.Migrations;

/// <inheritdoc />
public partial class _20261205035641_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BreakfastFoods",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                FoodGroup = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Calories = table.Column<int>(type: "INTEGER", nullable: false),
                IsVegetarian = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BreakfastFoods", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Hobbies",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                HoursPerWeek = table.Column<int>(type: "INTEGER", nullable: false),
                IsOutdoor = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hobbies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Movies",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Title = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Genre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                ReleaseYear = table.Column<int>(type: "INTEGER", nullable: false),
                Rating = table.Column<double>(type: "REAL", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Movies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TeamMembers",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Birthdate = table.Column<DateTime>(type: "TEXT", nullable: false),
                CollegeProgram = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                YearInProgram = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TeamMembers", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "BreakfastFoods",
            columns: new[] { "Id", "Calories", "FoodGroup", "IsVegetarian", "Name" },
            values: new object[,]
            {
                { 1, 350, "Grain", true, "Pancakes" },
                { 2, 200, "Protein", true, "Scrambled Eggs" },
                { 3, 160, "Protein", false, "Bacon" },
                { 4, 150, "Grain", true, "Oatmeal" },
                { 5, 130, "Dairy", true, "Greek Yogurt" },
                { 6, 120, "Fruit", true, "Fruit Bowl" }
            });

        migrationBuilder.InsertData(
            table: "Hobbies",
            columns: new[] { "Id", "Category", "HoursPerWeek", "IsOutdoor", "Name" },
            values: new object[,]
            {
                { 1, "Fitness", 4, true, "Hiking" },
                { 2, "Entertainment", 8, false, "Video Games" },
                { 3, "Creative", 5, false, "Cooking" },
                { 4, "Creative", 3, true, "Photography" },
                { 5, "Learning", 6, false, "Reading" },
                { 6, "Fitness", 3, true, "Cycling" }
            });

        migrationBuilder.InsertData(
            table: "Movies",
            columns: new[] { "Id", "Genre", "Rating", "ReleaseYear", "Title" },
            values: new object[,]
            {
                { 1, "Science Fiction", 8.6999999999999993, 1999, "The Matrix" },
                { 2, "Science Fiction", 8.8000000000000007, 2010, "Inception" },
                { 3, "Animation", 8.3000000000000007, 1995, "Toy Story" },
                { 4, "Action", 9.0, 2008, "The Dark Knight" },
                { 5, "Animation", 8.5999999999999996, 2001, "Spirited Away" },
                { 6, "Thriller", 8.0999999999999996, 1975, "Jaws" }
            });

        migrationBuilder.InsertData(
            table: "TeamMembers",
            columns: new[] { "Id", "Birthdate", "CollegeProgram", "FullName", "YearInProgram" },
            values: new object[,]
            {
                { 1, new DateTime(2007, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Trey Underhill", "Sophomore" },
                { 2, new DateTime(2004, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Sample Student One", "Freshman" },
                { 3, new DateTime(2003, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cybersecurity", "Sample Student Two", "Sophomore" },
                { 4, new DateTime(2002, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Computer Science", "Sample Student Three", "Junior" },
                { 5, new DateTime(2001, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information Technology", "Sample Student Four", "Senior" },
                { 6, new DateTime(2004, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Computer Science", "Sample Student Five", "Freshman" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BreakfastFoods");

        migrationBuilder.DropTable(
            name: "Hobbies");

        migrationBuilder.DropTable(
            name: "Movies");

        migrationBuilder.DropTable(
            name: "TeamMembers");
    }
}
