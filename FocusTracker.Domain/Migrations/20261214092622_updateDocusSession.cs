using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261214092622_updateDocusSession : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_UserBlueprints_UserId_BlueprintId",
            table: "UserBlueprints");

        migrationBuilder.AddColumn<int>(
            name: "FocusSessionId",
            table: "BuiltItems",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_UserBlueprints_UserId",
            table: "UserBlueprints",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_BuiltItems_FocusSessionId",
            table: "BuiltItems",
            column: "FocusSessionId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_BuiltItems_FocusSessions_FocusSessionId",
            table: "BuiltItems",
            column: "FocusSessionId",
            principalTable: "FocusSessions",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BuiltItems_FocusSessions_FocusSessionId",
            table: "BuiltItems");

        migrationBuilder.DropIndex(
            name: "IX_UserBlueprints_UserId",
            table: "UserBlueprints");

        migrationBuilder.DropIndex(
            name: "IX_BuiltItems_FocusSessionId",
            table: "BuiltItems");

        migrationBuilder.DropColumn(
            name: "FocusSessionId",
            table: "BuiltItems");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlueprints_UserId_BlueprintId",
            table: "UserBlueprints",
            columns: new[] { "UserId", "BlueprintId" },
            unique: true);
    }
}
