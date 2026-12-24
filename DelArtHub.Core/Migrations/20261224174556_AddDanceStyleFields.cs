using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DelArtHub.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddDanceStyleFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Shoes",
                schema: "public",
                table: "danceStyles",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShoesDescription",
                schema: "public",
                table: "danceStyles",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortDescription",
                schema: "public",
                table: "danceStyles",
                type: "character varying",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Shoes",
                schema: "public",
                table: "danceStyles");

            migrationBuilder.DropColumn(
                name: "ShoesDescription",
                schema: "public",
                table: "danceStyles");

            migrationBuilder.DropColumn(
                name: "ShortDescription",
                schema: "public",
                table: "danceStyles");
        }
    }
}
