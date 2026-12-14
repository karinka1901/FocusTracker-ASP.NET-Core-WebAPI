using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261214125957_updateFocusSession : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BuiltItems_FocusSessions_FocusSessionId",
            table: "BuiltItems");

        migrationBuilder.DropIndex(
            name: "IX_BuiltItems_FocusSessionId",
            table: "BuiltItems");

        migrationBuilder.DropColumn(
            name: "FocusSessionId",
            table: "BuiltItems");

        migrationBuilder.AddColumn<int>(
            name: "BlueprintId",
            table: "FocusSessions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "BuiltItemId",
            table: "FocusSessions",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_FocusSessions_BlueprintId",
            table: "FocusSessions",
            column: "BlueprintId");

        migrationBuilder.CreateIndex(
            name: "IX_FocusSessions_BuiltItemId",
            table: "FocusSessions",
            column: "BuiltItemId");

        migrationBuilder.AddForeignKey(
            name: "FK_FocusSessions_Blueprints_BlueprintId",
            table: "FocusSessions",
            column: "BlueprintId",
            principalTable: "Blueprints",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_FocusSessions_BuiltItems_BuiltItemId",
            table: "FocusSessions",
            column: "BuiltItemId",
            principalTable: "BuiltItems",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_FocusSessions_Blueprints_BlueprintId",
            table: "FocusSessions");

        migrationBuilder.DropForeignKey(
            name: "FK_FocusSessions_BuiltItems_BuiltItemId",
            table: "FocusSessions");

        migrationBuilder.DropIndex(
            name: "IX_FocusSessions_BlueprintId",
            table: "FocusSessions");

        migrationBuilder.DropIndex(
            name: "IX_FocusSessions_BuiltItemId",
            table: "FocusSessions");

        migrationBuilder.DropColumn(
            name: "BlueprintId",
            table: "FocusSessions");

        migrationBuilder.DropColumn(
            name: "BuiltItemId",
            table: "FocusSessions");

        migrationBuilder.AddColumn<int>(
            name: "FocusSessionId",
            table: "BuiltItems",
            type: "int",
            nullable: false,
            defaultValue: 0);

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
}
