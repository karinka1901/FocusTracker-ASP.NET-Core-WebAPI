using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261214051220_UpdateBuiltItem : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_UserBlueprints_Blueprints_BlueprintsId",
            table: "UserBlueprints");

        migrationBuilder.DropIndex(
            name: "IX_UserBlueprints_BlueprintsId",
            table: "UserBlueprints");

        migrationBuilder.DropColumn(
            name: "BlueprintsId",
            table: "UserBlueprints");

        migrationBuilder.DropColumn(
            name: "ImageUrl",
            table: "Blueprints");

        migrationBuilder.RenameColumn(
            name: "DecorationId",
            table: "UserBlueprints",
            newName: "BlueprintId");

        migrationBuilder.RenameIndex(
            name: "IX_UserBlueprints_UserId_DecorationId",
            table: "UserBlueprints",
            newName: "IX_UserBlueprints_UserId_BlueprintId");

        migrationBuilder.RenameColumn(
            name: "RequiredMinutes",
            table: "Blueprints",
            newName: "CostMinutes");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlueprints_BlueprintId",
            table: "UserBlueprints",
            column: "BlueprintId");

        migrationBuilder.AddForeignKey(
            name: "FK_UserBlueprints_Blueprints_BlueprintId",
            table: "UserBlueprints",
            column: "BlueprintId",
            principalTable: "Blueprints",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_UserBlueprints_Blueprints_BlueprintId",
            table: "UserBlueprints");

        migrationBuilder.DropIndex(
            name: "IX_UserBlueprints_BlueprintId",
            table: "UserBlueprints");

        migrationBuilder.RenameColumn(
            name: "BlueprintId",
            table: "UserBlueprints",
            newName: "DecorationId");

        migrationBuilder.RenameIndex(
            name: "IX_UserBlueprints_UserId_BlueprintId",
            table: "UserBlueprints",
            newName: "IX_UserBlueprints_UserId_DecorationId");

        migrationBuilder.RenameColumn(
            name: "CostMinutes",
            table: "Blueprints",
            newName: "RequiredMinutes");

        migrationBuilder.AddColumn<int>(
            name: "BlueprintsId",
            table: "UserBlueprints",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "ImageUrl",
            table: "Blueprints",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlueprints_BlueprintsId",
            table: "UserBlueprints",
            column: "BlueprintsId");

        migrationBuilder.AddForeignKey(
            name: "FK_UserBlueprints_Blueprints_BlueprintsId",
            table: "UserBlueprints",
            column: "BlueprintsId",
            principalTable: "Blueprints",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
