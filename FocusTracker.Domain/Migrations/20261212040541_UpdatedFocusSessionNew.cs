using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261212040541_UpdatedFocusSessionNew : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<TimeSpan>(
            name: "ActualDuration",
            table: "FocusSessions",
            type: "time",
            nullable: true,
            oldClrType: typeof(TimeSpan),
            oldType: "time");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<TimeSpan>(
            name: "ActualDuration",
            table: "FocusSessions",
            type: "time",
            nullable: false,
            defaultValue: new TimeSpan(0, 0, 0, 0, 0),
            oldClrType: typeof(TimeSpan),
            oldType: "time",
            oldNullable: true);
    }
}
