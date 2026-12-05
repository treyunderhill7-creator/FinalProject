using FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<BreakfastFood> BreakfastFoods => Set<BreakfastFood>();
    public DbSet<Movie> Movies => Set<Movie>();

    // Seed data: inserted into the database by the migrations
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeamMember>().HasData(
            new TeamMember { Id = 1, FullName = "Trey Underhill", Birthdate = new DateTime(2007, 5,31), CollegeProgram = "Information Technology", YearInProgram = "Sophomore" },
            new TeamMember { Id = 2, FullName = "Sample Student One", Birthdate = new DateTime(2004, 3, 14), CollegeProgram = "Information Technology", YearInProgram = "Freshman" },
            new TeamMember { Id = 3, FullName = "Sample Student Two", Birthdate = new DateTime(2003, 7, 2), CollegeProgram = "Cybersecurity", YearInProgram = "Sophomore" },
            new TeamMember { Id = 4, FullName = "Sample Student Three", Birthdate = new DateTime(2002, 11, 23), CollegeProgram = "Computer Science", YearInProgram = "Junior" },
            new TeamMember { Id = 5, FullName = "Sample Student Four", Birthdate = new DateTime(2001, 5, 9), CollegeProgram = "Information Technology", YearInProgram = "Senior" },
            new TeamMember { Id = 6, FullName = "Sample Student Five", Birthdate = new DateTime(2004, 9, 30), CollegeProgram = "Computer Science", YearInProgram = "Freshman" });

        modelBuilder.Entity<Hobby>().HasData(
            new Hobby { Id = 1, Name = "Hiking", Category = "Fitness", HoursPerWeek = 4, IsOutdoor = true },
            new Hobby { Id = 2, Name = "Video Games", Category = "Entertainment", HoursPerWeek = 8, IsOutdoor = false },
            new Hobby { Id = 3, Name = "Cooking", Category = "Creative", HoursPerWeek = 5, IsOutdoor = false },
            new Hobby { Id = 4, Name = "Photography", Category = "Creative", HoursPerWeek = 3, IsOutdoor = true },
            new Hobby { Id = 5, Name = "Reading", Category = "Learning", HoursPerWeek = 6, IsOutdoor = false },
            new Hobby { Id = 6, Name = "Cycling", Category = "Fitness", HoursPerWeek = 3, IsOutdoor = true });

        modelBuilder.Entity<BreakfastFood>().HasData(
            new BreakfastFood { Id = 1, Name = "Pancakes", FoodGroup = "Grain", Calories = 350, IsVegetarian = true },
            new BreakfastFood { Id = 2, Name = "Scrambled Eggs", FoodGroup = "Protein", Calories = 200, IsVegetarian = true },
            new BreakfastFood { Id = 3, Name = "Bacon", FoodGroup = "Protein", Calories = 160, IsVegetarian = false },
            new BreakfastFood { Id = 4, Name = "Oatmeal", FoodGroup = "Grain", Calories = 150, IsVegetarian = true },
            new BreakfastFood { Id = 5, Name = "Greek Yogurt", FoodGroup = "Dairy", Calories = 130, IsVegetarian = true },
            new BreakfastFood { Id = 6, Name = "Fruit Bowl", FoodGroup = "Fruit", Calories = 120, IsVegetarian = true });

        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Title = "The Matrix", Genre = "Science Fiction", ReleaseYear = 1999, Rating = 8.7 },
            new Movie { Id = 2, Title = "Inception", Genre = "Science Fiction", ReleaseYear = 2010, Rating = 8.8 },
            new Movie { Id = 3, Title = "Toy Story", Genre = "Animation", ReleaseYear = 1995, Rating = 8.3 },
            new Movie { Id = 4, Title = "The Dark Knight", Genre = "Action", ReleaseYear = 2008, Rating = 9.0 },
            new Movie { Id = 5, Title = "Spirited Away", Genre = "Animation", ReleaseYear = 2001, Rating = 8.6 },
            new Movie { Id = 6, Title = "Jaws", Genre = "Thriller", ReleaseYear = 1975, Rating = 8.1 });
    }
}
