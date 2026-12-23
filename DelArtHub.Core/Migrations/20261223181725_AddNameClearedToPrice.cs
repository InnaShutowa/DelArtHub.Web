using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DelArtHub.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddNameClearedToPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameCleared",
                schema: "public",
                table: "prices",
                type: "character varying",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NameCleared",
                schema: "public",
                table: "prices");
        }
    }
}
