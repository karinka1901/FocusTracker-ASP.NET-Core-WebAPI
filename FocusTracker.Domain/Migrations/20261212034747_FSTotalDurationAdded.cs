using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261212034747_FSTotalDurationAdded : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "TotalDurationMinutes",
            table: "FocusSessions",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TotalDurationMinutes",
            table: "FocusSessions");
    }
}
