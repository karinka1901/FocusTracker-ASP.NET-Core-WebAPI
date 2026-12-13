using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocusTracker.Domain.Migrations;

/// <inheritdoc />
public partial class _20261213105644_AddWeatherLocation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<double>(
            name: "WeatherLatitude",
            table: "AspNetUsers",
            type: "float",
            nullable: true);

        migrationBuilder.AddColumn<double>(
            name: "WeatherLongitude",
            table: "AspNetUsers",
            type: "float",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "WeatherLatitude",
            table: "AspNetUsers");

        migrationBuilder.DropColumn(
            name: "WeatherLongitude",
            table: "AspNetUsers");
    }
}
