using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261212104857_AddUserDecorationUniqueIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Coins",
            table: "UserProgress");

        migrationBuilder.RenameColumn(
            name: "XP",
            table: "UserProgress",
            newName: "TotalFocusMinutes");

        migrationBuilder.RenameColumn(
            name: "Level",
            table: "UserProgress",
            newName: "FocusMinutes");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "TotalFocusMinutes",
            table: "UserProgress",
            newName: "XP");

        migrationBuilder.RenameColumn(
            name: "FocusMinutes",
            table: "UserProgress",
            newName: "Level");

        migrationBuilder.AddColumn<int>(
            name: "Coins",
            table: "UserProgress",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }
}
