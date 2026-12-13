using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261213131256_RenamedTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UserDecorations");

        migrationBuilder.DropTable(
            name: "Decorations");

        migrationBuilder.CreateTable(
            name: "Blueprints",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RequiredMinutes = table.Column<int>(type: "int", nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Blueprints", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserBlueprints",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DecorationId = table.Column<int>(type: "int", nullable: false),
                BlueprintsId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserBlueprints", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserBlueprints_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserBlueprints_Blueprints_BlueprintsId",
                    column: x => x.BlueprintsId,
                    principalTable: "Blueprints",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BuiltItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserBLueprintId = table.Column<int>(type: "int", nullable: false),
                ItemStatus = table.Column<int>(type: "int", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsPlaced = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BuiltItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_BuiltItems_UserBlueprints_UserBLueprintId",
                    column: x => x.UserBLueprintId,
                    principalTable: "UserBlueprints",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_BuiltItems_UserBLueprintId",
            table: "BuiltItems",
            column: "UserBLueprintId");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlueprints_BlueprintsId",
            table: "UserBlueprints",
            column: "BlueprintsId");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlueprints_UserId_DecorationId",
            table: "UserBlueprints",
            columns: new[] { "UserId", "DecorationId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BuiltItems");

        migrationBuilder.DropTable(
            name: "UserBlueprints");

        migrationBuilder.DropTable(
            name: "Blueprints");

        migrationBuilder.CreateTable(
            name: "Decorations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RequiredMinutes = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Decorations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserDecorations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DecorationId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                IsPlaced = table.Column<bool>(type: "bit", nullable: false),
                UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserDecorations", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserDecorations_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserDecorations_Decorations_DecorationId",
                    column: x => x.DecorationId,
                    principalTable: "Decorations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_UserDecorations_DecorationId",
            table: "UserDecorations",
            column: "DecorationId");

        migrationBuilder.CreateIndex(
            name: "IX_UserDecorations_UserId_DecorationId",
            table: "UserDecorations",
            columns: new[] { "UserId", "DecorationId" },
            unique: true);
    }
}
