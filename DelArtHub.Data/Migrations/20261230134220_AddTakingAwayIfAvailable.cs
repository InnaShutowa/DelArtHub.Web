using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DelArtHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTakingAwayIfAvailable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IfAvailable",
                schema: "public",
                table: "takingAway",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IfAvailable",
                schema: "public",
                table: "takingAway");
        }
    }
}
