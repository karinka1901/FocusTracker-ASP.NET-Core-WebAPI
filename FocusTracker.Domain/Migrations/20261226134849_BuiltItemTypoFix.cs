using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261226134849_BuiltItemTypoFix : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BuiltItems_UserBlueprints_UserBLueprintId",
            table: "BuiltItems");

        migrationBuilder.RenameColumn(
            name: "UserBLueprintId",
            table: "BuiltItems",
            newName: "UserBlueprintId");

        migrationBuilder.RenameIndex(
            name: "IX_BuiltItems_UserBLueprintId",
            table: "BuiltItems",
            newName: "IX_BuiltItems_UserBlueprintId");

        migrationBuilder.AddForeignKey(
            name: "FK_BuiltItems_UserBlueprints_UserBlueprintId",
            table: "BuiltItems",
            column: "UserBlueprintId",
            principalTable: "UserBlueprints",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BuiltItems_UserBlueprints_UserBlueprintId",
            table: "BuiltItems");

        migrationBuilder.RenameColumn(
            name: "UserBlueprintId",
            table: "BuiltItems",
            newName: "UserBLueprintId");

        migrationBuilder.RenameIndex(
            name: "IX_BuiltItems_UserBlueprintId",
            table: "BuiltItems",
            newName: "IX_BuiltItems_UserBLueprintId");

        migrationBuilder.AddForeignKey(
            name: "FK_BuiltItems_UserBlueprints_UserBLueprintId",
            table: "BuiltItems",
            column: "UserBLueprintId",
            principalTable: "UserBlueprints",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
