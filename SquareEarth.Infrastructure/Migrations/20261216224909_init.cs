using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquareEarth.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261216224909_init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PointsListModel",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PointsListModel", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PointModel",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                X = table.Column<double>(type: "REAL", nullable: false),
                Y = table.Column<double>(type: "REAL", nullable: false),
                ListId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PointModel", x => x.Id);
                table.ForeignKey(
                    name: "FK_PointModel_PointsListModel_ListId",
                    column: x => x.ListId,
                    principalTable: "PointsListModel",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PointModel_ListId",
            table: "PointModel",
            column: "ListId");

        migrationBuilder.CreateIndex(
            name: "IX_PointModel_X_Y",
            table: "PointModel",
            columns: new[] { "X", "Y" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PointModel");

        migrationBuilder.DropTable(
            name: "PointsListModel");
    }
}
