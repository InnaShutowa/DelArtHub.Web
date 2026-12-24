using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DelArtHub.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddTakingAway : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "public",
                table: "danceStyles",
                type: "character varying",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "takingAway",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_takingAway", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "takingAwayDanceStyles",
                schema: "public",
                columns: table => new
                {
                    takingAwayId = table.Column<int>(type: "integer", nullable: false),
                    danceStyleId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_takingAwayDanceStyles", x => new { x.takingAwayId, x.danceStyleId });
                    table.ForeignKey(
                        name: "FK_takingAwayDanceStyles_danceStyles_danceStyleId",
                        column: x => x.danceStyleId,
                        principalSchema: "public",
                        principalTable: "danceStyles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_takingAwayDanceStyles_takingAway_takingAwayId",
                        column: x => x.takingAwayId,
                        principalSchema: "public",
                        principalTable: "takingAway",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_takingAwayDanceStyles_danceStyleId",
                schema: "public",
                table: "takingAwayDanceStyles",
                column: "danceStyleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "takingAwayDanceStyles",
                schema: "public");

            migrationBuilder.DropTable(
                name: "takingAway",
                schema: "public");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "public",
                table: "danceStyles");
        }
    }
}
