using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261212040326_UpdatedFocusSession : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_FocusSessions_Tasks_TaskItemId",
            table: "FocusSessions");

        migrationBuilder.DropIndex(
            name: "IX_FocusSessions_TaskItemId",
            table: "FocusSessions");

        migrationBuilder.DropColumn(
            name: "DurationMinutes",
            table: "FocusSessions");

        migrationBuilder.DropColumn(
            name: "TaskItemId",
            table: "FocusSessions");

        migrationBuilder.RenameColumn(
            name: "TotalDurationMinutes",
            table: "FocusSessions",
            newName: "PlannedDurationMinutes");

        migrationBuilder.AddColumn<TimeSpan>(
            name: "ActualDuration",
            table: "FocusSessions",
            type: "time",
            nullable: false,
            defaultValue: new TimeSpan(0, 0, 0, 0, 0));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ActualDuration",
            table: "FocusSessions");

        migrationBuilder.RenameColumn(
            name: "PlannedDurationMinutes",
            table: "FocusSessions",
            newName: "TotalDurationMinutes");

        migrationBuilder.AddColumn<int>(
            name: "DurationMinutes",
            table: "FocusSessions",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "TaskItemId",
            table: "FocusSessions",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_FocusSessions_TaskItemId",
            table: "FocusSessions",
            column: "TaskItemId");

        migrationBuilder.AddForeignKey(
            name: "FK_FocusSessions_Tasks_TaskItemId",
            table: "FocusSessions",
            column: "TaskItemId",
            principalTable: "Tasks",
            principalColumn: "Id");
    }
}
