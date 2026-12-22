using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DelArtHub.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddIsIndividualToTrainings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIndividual",
                schema: "public",
                table: "prices",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsIndividual",
                schema: "public",
                table: "prices");
        }
    }
}
