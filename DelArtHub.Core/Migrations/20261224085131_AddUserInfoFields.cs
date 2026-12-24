using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DelArtHub.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddUserInfoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "achievements",
                schema: "public",
                table: "users",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "fullInfo",
                schema: "public",
                table: "users",
                type: "character varying",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shortInfo",
                schema: "public",
                table: "users",
                type: "character varying",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "achievements",
                schema: "public",
                table: "users");

            migrationBuilder.DropColumn(
                name: "fullInfo",
                schema: "public",
                table: "users");

            migrationBuilder.DropColumn(
                name: "shortInfo",
                schema: "public",
                table: "users");
        }
    }
}
