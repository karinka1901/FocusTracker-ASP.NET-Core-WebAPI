using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261211120125_RolesSeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "a5162f6d-414a-4851-a1b6-de4c5011bf5b", "f5902261-5924-4abe-ab0d-a80b92e72d54", "User", "USER" },
                { "af6c7b82-bf3b-4e1f-b8d1-60203d76371f", "8b4295dc-18f3-4376-b2df-b36ef576b351", "Admin", "ADMIN" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "a5162f6d-414a-4851-a1b6-de4c5011bf5b");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "af6c7b82-bf3b-4e1f-b8d1-60203d76371f");
    }
}
