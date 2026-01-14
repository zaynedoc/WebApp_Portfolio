using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp_Portfolio.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsImportantToContactMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsImportant",
                table: "ContactMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsImportant",
                table: "ContactMessages");
        }
    }
}
