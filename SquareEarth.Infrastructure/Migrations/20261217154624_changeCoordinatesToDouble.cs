using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquareEarth.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261217154624_changeCoordinatesToDouble : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(
            name: "Y",
            table: "PointsTable",
            type: "REAL",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AlterColumn<double>(
            name: "X",
            table: "PointsTable",
            type: "REAL",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "INTEGER");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "Y",
            table: "PointsTable",
            type: "INTEGER",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "REAL");

        migrationBuilder.AlterColumn<int>(
            name: "X",
            table: "PointsTable",
            type: "INTEGER",
            nullable: false,
            oldClrType: typeof(double),
            oldType: "REAL");
    }
}
