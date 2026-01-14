/*
 * ApplicationDbContext.cs - The database context for Entity Framework Core
 * 
 * Inherits from IdentityDbContext for ASP.NET Core Identity support.
 * Each DbSet represents a table in the database.
 */

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<BlogPost>()
                .HasIndex(b => b.Slug)
                .IsUnique();

            builder.Entity<Project>().HasData(
                new Project
                {
                    Id = 1,
                    Title = "Portfolio Website",
                    Description = "A personal portfolio built with ASP.NET Core Razor Pages. Learning project focused on layouts, partials, and Tag Helpers.",
                    ImageUrl = "~/images/website.png",
                    Year = 2025,
                    EndYear = null,
                    Tags = "C#, ASP.NET Core, Razor Pages, Entity Framework",
                    GitHubUrl = "https://github.com/zaynedoc/WebApp_Portfolio",
                    IsPublished = true,
                    DisplayOrder = 1,
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Project
                {
                    Id = 2,
                    Title = "Roblox Game",
                    Description = "A small Roblox game developed with Lua scripting. The game places a brick every day until a house is constructed.",
                    ImageUrl = "~/images/roblox.png",
                    Year = 2024,
                    EndYear = null,
                    Tags = "Lua, Roblox Studio",
                    LiveUrl = "https://www.roblox.com/games/17610203181/Masters-Degree-of-Time",
                    IsPublished = true,
                    DisplayOrder = 2,
                    CreatedAt = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            builder.Entity<Skill>().HasData(
                new Skill 
                { 
                    Id = 1, 
                    Name = "ASP.NET Core", 
                    IconClass = "bi-code-slash",
                    YearStarted = 2025, 
                    Category = "Framework", 
                    DisplayOrder = 1,
                    ProficiencyLevel = 2,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 2, 
                    Name = "Entity Framework", 
                    IconClass = "bi-database", 
                    YearStarted = 2025, 
                    Category = "Framework", 
                    DisplayOrder = 2,
                    ProficiencyLevel = 2,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 3, 
                    Name = "C#", 
                    IconClass = "bi-filetype-cs", 
                    YearStarted = 2024, 
                    Category = "Language", 
                    DisplayOrder = 1,
                    ProficiencyLevel = 3,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 4, 
                    Name = "Lua", 
                    CustomIconPath = "~/images/lua.png",
                    YearStarted = 2024, 
                    Category = "Language", 
                    DisplayOrder = 2,
                    ProficiencyLevel = 3,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 5, 
                    Name = "Java", 
                    IconClass = "bi-filetype-java", 
                    YearStarted = 2024, 
                    Category = "Language", 
                    DisplayOrder = 3,
                    ProficiencyLevel = 2,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 6, 
                    Name = "SQL", 
                    IconClass = "bi-database", 
                    YearStarted = 2023, 
                    Category = "Database", 
                    DisplayOrder = 1,
                    ProficiencyLevel = 3,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 7, 
                    Name = "Git", 
                    IconClass = "bi-git", 
                    YearStarted = 2023, 
                    Category = "Tool", 
                    DisplayOrder = 2,
                    ProficiencyLevel = 3,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                },
                new Skill 
                { 
                    Id = 8, 
                    Name = "Python", 
                    IconClass = "bi-filetype-py", 
                    YearStarted = 2022, 
                    Category = "Language", 
                    DisplayOrder = 1,
                    ProficiencyLevel = 2,
                    ShowOnHomePage = true,
                    ShowOnAboutPage = true,
                    IsPublished = true
                }
            );

            builder.Entity<BlogPost>().HasData(
                new BlogPost
                {
                    Id = 1,
                    Title = "Getting Started with Razor Pages",
                    Slug = "getting-started-with-razor-pages",
                    Excerpt = "My journey learning ASP.NET Core Razor Pages and what I've discovered along the way.",
                    Content = "Full blog post content goes here. You can write as much as you want...",
                    Author = "Zayne Dockery",
                    PublishedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    CreatedAt = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc)
                },
                new BlogPost
                {
                    Id = 2,
                    Title = "Understanding Layouts and Partial Views",
                    Slug = "understanding-layouts-and-partial-views",
                    Excerpt = "How to structure your Razor Pages project for maintainability and code reuse.",
                    Content = "Full blog post content goes here...",
                    Author = "Zayne Dockery",
                    PublishedDate = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    CreatedAt = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc)
                },
                new BlogPost
                {
                    Id = 3,
                    Title = "My First Portfolio Website",
                    Slug = "my-first-portfolio-website",
                    Excerpt = "Building a personal portfolio as a learning project and what I learned along the way.",
                    Content = "Full blog post content goes here...",
                    Author = "Zayne Dockery",
                    PublishedDate = new DateTime(2025, 1, 5, 0, 0, 0, DateTimeKind.Utc),
                    IsPublished = true,
                    CreatedAt = new DateTime(2025, 1, 5, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}