using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DelArtHub.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMediaInfra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mediaFiles",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fileName = table.Column<string>(type: "character varying", nullable: false),
                    objectKey = table.Column<string>(type: "character varying", nullable: false),
                    contentType = table.Column<string>(type: "character varying", nullable: false),
                    size = table.Column<long>(type: "bigint", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    isDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    previewObjectKey = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mediaFiles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "mediaAttachments",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    mediaFileId = table.Column<Guid>(type: "uuid", nullable: false),
                    danceStyleId = table.Column<int>(type: "integer", nullable: true),
                    userId = table.Column<long>(type: "bigint", nullable: true),
                    groupId = table.Column<long>(type: "bigint", nullable: true),
                    type = table.Column<int>(type: "integer", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mediaAttachments", x => x.id);
                    table.ForeignKey(
                        name: "FK_mediaAttachments_danceStyles_danceStyleId",
                        column: x => x.danceStyleId,
                        principalSchema: "public",
                        principalTable: "danceStyles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_mediaAttachments_groups_groupId",
                        column: x => x.groupId,
                        principalSchema: "public",
                        principalTable: "groups",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_mediaAttachments_mediaFiles_mediaFileId",
                        column: x => x.mediaFileId,
                        principalSchema: "public",
                        principalTable: "mediaFiles",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_mediaAttachments_users_userId",
                        column: x => x.userId,
                        principalSchema: "public",
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_mediaAttachments_danceStyleId",
                schema: "public",
                table: "mediaAttachments",
                column: "danceStyleId");

            migrationBuilder.CreateIndex(
                name: "IX_mediaAttachments_groupId",
                schema: "public",
                table: "mediaAttachments",
                column: "groupId");

            migrationBuilder.CreateIndex(
                name: "IX_mediaAttachments_mediaFileId",
                schema: "public",
                table: "mediaAttachments",
                column: "mediaFileId");

            migrationBuilder.CreateIndex(
                name: "IX_mediaAttachments_userId",
                schema: "public",
                table: "mediaAttachments",
                column: "userId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mediaAttachments",
                schema: "public");

            migrationBuilder.DropTable(
                name: "mediaFiles",
                schema: "public");
        }
    }
}
