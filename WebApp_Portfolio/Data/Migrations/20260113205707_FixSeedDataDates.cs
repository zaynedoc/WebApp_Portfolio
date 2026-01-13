using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApp_Portfolio.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedDataDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Skills_Category",
                table: "Skills");

            migrationBuilder.DropIndex(
                name: "IX_Skills_YearStarted",
                table: "Skills");

            migrationBuilder.DropIndex(
                name: "IX_Projects_IsPublished",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_Year",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_ContactMessages_IsRead",
                table: "ContactMessages");

            migrationBuilder.DropIndex(
                name: "IX_ContactMessages_SubmittedAt",
                table: "ContactMessages");

            migrationBuilder.DropIndex(
                name: "IX_BlogPosts_IsPublished",
                table: "BlogPosts");

            migrationBuilder.DropIndex(
                name: "IX_BlogPosts_PublishedDate",
                table: "BlogPosts");

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Content",
                value: "Full blog post content goes here. You can write as much as you want...");

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "Excerpt" },
                values: new object[] { "Full blog post content goes here...", "How to structure your Razor Pages project for maintainability and code reuse." });

            migrationBuilder.InsertData(
                table: "BlogPosts",
                columns: new[] { "Id", "Author", "Content", "CreatedAt", "Excerpt", "ImageUrl", "IsPublished", "PublishedDate", "Slug", "Title", "UpdatedAt" },
                values: new object[] { 3, "Zayne Dockery", "Full blog post content goes here...", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Building a personal portfolio as a learning project and what I learned along the way.", null, true, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "my-first-portfolio-website", "My First Portfolio Website", null });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                column: "Tags",
                value: "C#, ASP.NET Core, Razor Pages, Entity Framework");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DisplayOrder", "Tags" },
                values: new object[] { 2, "Lua, Roblox Studio" });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name", "YearStarted" },
                values: new object[] { "Framework", 1, "bi-code-slash", "ASP.NET Core", 2025 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name", "YearStarted" },
                values: new object[] { "Framework", 2, "bi-database", "Entity Framework", 2025 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CustomIconPath", "DisplayOrder", "IconClass", "Name", "YearStarted" },
                values: new object[] { null, 1, "bi-filetype-cs", "C#", 2024 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "CustomIconPath", "DisplayOrder", "IconClass", "Name", "ProficiencyLevel", "YearStarted" },
                values: new object[] { "Language", "~/images/lua.png", 2, null, "Lua", 3, 2024 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name" },
                values: new object[] { "Language", 3, "bi-filetype-java", "Java" });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name", "ProficiencyLevel" },
                values: new object[] { "Database", 1, "bi-database", "SQL", 3 });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Category", "CustomIconPath", "DisplayOrder", "IconClass", "IsPublished", "Name", "ProficiencyLevel", "ShowOnAboutPage", "ShowOnHomePage", "YearStarted" },
                values: new object[,]
                {
                    { 7, "Tool", null, 2, "bi-git", true, "Git", 3, true, true, 2023 },
                    { 8, "Language", null, 1, "bi-filetype-py", true, "Python", 2, true, true, 2022 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Content",
                value: "<p>This is my first blog post about learning Razor Pages...</p>");

            migrationBuilder.UpdateData(
                table: "BlogPosts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "Excerpt" },
                values: new object[] { "<p>Layouts and partials are essential for keeping your code DRY...</p>", "How to structure your Razor Pages project for maintainability and reusability." });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                column: "Tags",
                value: "C#,ASP.NET Core,Razor Pages,SQL");

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DisplayOrder", "Tags" },
                values: new object[] { 1, "Lua,Roblox Studio" });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name", "YearStarted" },
                values: new object[] { "Language", 0, "bi-filetype-cs", "C#", 2024 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name", "YearStarted" },
                values: new object[] { "Language", 0, "bi-filetype-java", "Java", 2023 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CustomIconPath", "DisplayOrder", "IconClass", "Name", "YearStarted" },
                values: new object[] { "~/images/lua.png", 0, null, "Lua", 2022 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "CustomIconPath", "DisplayOrder", "IconClass", "Name", "ProficiencyLevel", "YearStarted" },
                values: new object[] { "Framework", null, 0, "bi-code-slash", "ASP.NET Core", 1, 2025 });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name" },
                values: new object[] { "Database", 0, "bi-database", "SQL" });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Category", "DisplayOrder", "IconClass", "Name", "ProficiencyLevel" },
                values: new object[] { "Tool", 0, "bi-git", "Git", 2 });

            migrationBuilder.CreateIndex(
                name: "IX_Skills_Category",
                table: "Skills",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_YearStarted",
                table: "Skills",
                column: "YearStarted");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_IsPublished",
                table: "Projects",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Year",
                table: "Projects",
                column: "Year");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_IsRead",
                table: "ContactMessages",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_SubmittedAt",
                table: "ContactMessages",
                column: "SubmittedAt");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_IsPublished",
                table: "BlogPosts",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_PublishedDate",
                table: "BlogPosts",
                column: "PublishedDate");
        }
    }
}
