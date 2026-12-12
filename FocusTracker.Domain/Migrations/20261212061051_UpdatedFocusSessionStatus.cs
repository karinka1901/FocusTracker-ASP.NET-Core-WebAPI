using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261212061051_UpdatedFocusSessionStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsCompleted",
            table: "FocusSessions");

        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "FocusSessions",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Status",
            table: "FocusSessions");

        migrationBuilder.AddColumn<bool>(
            name: "IsCompleted",
            table: "FocusSessions",
            type: "bit",
            nullable: false,
            defaultValue: false);
    }
}
