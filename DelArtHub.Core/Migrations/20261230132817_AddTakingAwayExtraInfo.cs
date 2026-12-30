using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DelArtHub.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddTakingAwayExtraInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExtraInfo",
                schema: "public",
                table: "takingAway",
                type: "character varying",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtraInfo",
                schema: "public",
                table: "takingAway");
        }
    }
}
