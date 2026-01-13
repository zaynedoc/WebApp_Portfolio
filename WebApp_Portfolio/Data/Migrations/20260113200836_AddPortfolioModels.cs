using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApp_Portfolio.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPortfolioModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlogPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Excerpt = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PublishedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogPosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsReplied = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false),
                    EndYear = table.Column<int>(type: "int", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GitHubUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LiveUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CustomIconPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    YearStarted = table.Column<int>(type: "int", nullable: false),
                    ProficiencyLevel = table.Column<int>(type: "int", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    ShowOnHomePage = table.Column<bool>(type: "bit", nullable: false),
                    ShowOnAboutPage = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BlogPosts",
                columns: new[] { "Id", "Author", "Content", "CreatedAt", "Excerpt", "ImageUrl", "IsPublished", "PublishedDate", "Slug", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Zayne Dockery", "<p>This is my first blog post about learning Razor Pages...</p>", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "My journey learning ASP.NET Core Razor Pages and what I've discovered along the way.", null, true, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "getting-started-with-razor-pages", "Getting Started with Razor Pages", null },
                    { 2, "Zayne Dockery", "<p>Layouts and partials are essential for keeping your code DRY...</p>", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "How to structure your Razor Pages project for maintainability and reusability.", null, true, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "understanding-layouts-and-partial-views", "Understanding Layouts and Partial Views", null }
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "Description", "DisplayOrder", "EndYear", "GitHubUrl", "ImageUrl", "IsPublished", "LiveUrl", "Tags", "Title", "Year" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A personal portfolio built with ASP.NET Core Razor Pages. Learning project focused on layouts, partials, and Tag Helpers.", 1, null, "https://github.com/zaynedoc/WebApp_Portfolio", "~/images/website.png", true, null, "C#,ASP.NET Core,Razor Pages,SQL", "Portfolio Website", 2025 },
                    { 2, new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A small Roblox game developed with Lua scripting. The game places a brick every day until a house is constructed.", 1, null, null, "~/images/roblox.png", true, "https://www.roblox.com/games/17610203181/Masters-Degree-of-Time", "Lua,Roblox Studio", "Roblox Game", 2024 }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "CustomIconPath", "DisplayOrder", "IconClass", "IsPublished", "Name", "ProficiencyLevel", "ShowOnAboutPage", "ShowOnHomePage", "YearStarted" },
                values: new object[,]
                {
                    { 1, "Language", null, 0, "bi-filetype-cs", true, "C#", 2, true, true, 2024 },
                    { 2, "Language", null, 0, "bi-filetype-java", true, "Java", 2, true, true, 2023 },
                    { 3, "Language", "~/images/lua.png", 0, null, true, "Lua", 3, true, true, 2022 },
                    { 4, "Framework", null, 0, "bi-code-slash", true, "ASP.NET Core", 1, true, true, 2025 },
                    { 5, "Database", null, 0, "bi-database", true, "SQL", 2, true, true, 2024 },
                    { 6, "Tool", null, 0, "bi-git", true, "Git", 2, true, true, 2023 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_IsPublished",
                table: "BlogPosts",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_PublishedDate",
                table: "BlogPosts",
                column: "PublishedDate");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_Slug",
                table: "BlogPosts",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_IsRead",
                table: "ContactMessages",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_SubmittedAt",
                table: "ContactMessages",
                column: "SubmittedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_IsPublished",
                table: "Projects",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Year",
                table: "Projects",
                column: "Year");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_Category",
                table: "Skills",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_YearStarted",
                table: "Skills",
                column: "YearStarted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogPosts");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Skills");
        }
    }
}
