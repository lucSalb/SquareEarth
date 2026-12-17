using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SquareEarth.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261217014210_CompositePointKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_PointModel_PointsListModel_ListId",
            table: "PointModel");

        migrationBuilder.DropPrimaryKey(
            name: "PK_PointsListModel",
            table: "PointsListModel");

        migrationBuilder.DropPrimaryKey(
            name: "PK_PointModel",
            table: "PointModel");

        migrationBuilder.DropIndex(
            name: "IX_PointModel_ListId",
            table: "PointModel");

        migrationBuilder.DropIndex(
            name: "IX_PointModel_X_Y",
            table: "PointModel");

        migrationBuilder.DropColumn(
            name: "Id",
            table: "PointModel");

        migrationBuilder.RenameTable(
            name: "PointsListModel",
            newName: "PointsListTable");

        migrationBuilder.RenameTable(
            name: "PointModel",
            newName: "PointsTable");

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

        migrationBuilder.AddPrimaryKey(
            name: "PK_PointsListTable",
            table: "PointsListTable",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_PointsTable",
            table: "PointsTable",
            columns: new[] { "ListId", "X", "Y" });

        migrationBuilder.AddForeignKey(
            name: "FK_PointsTable_PointsListTable_ListId",
            table: "PointsTable",
            column: "ListId",
            principalTable: "PointsListTable",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_PointsTable_PointsListTable_ListId",
            table: "PointsTable");

        migrationBuilder.DropPrimaryKey(
            name: "PK_PointsTable",
            table: "PointsTable");

        migrationBuilder.DropPrimaryKey(
            name: "PK_PointsListTable",
            table: "PointsListTable");

        migrationBuilder.RenameTable(
            name: "PointsTable",
            newName: "PointModel");

        migrationBuilder.RenameTable(
            name: "PointsListTable",
            newName: "PointsListModel");

        migrationBuilder.AlterColumn<double>(
            name: "Y",
            table: "PointModel",
            type: "REAL",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AlterColumn<double>(
            name: "X",
            table: "PointModel",
            type: "REAL",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AddColumn<Guid>(
            name: "Id",
            table: "PointModel",
            type: "TEXT",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddPrimaryKey(
            name: "PK_PointModel",
            table: "PointModel",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_PointsListModel",
            table: "PointsListModel",
            column: "Id");

        migrationBuilder.CreateIndex(
            name: "IX_PointModel_ListId",
            table: "PointModel",
            column: "ListId");

        migrationBuilder.CreateIndex(
            name: "IX_PointModel_X_Y",
            table: "PointModel",
            columns: new[] { "X", "Y" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_PointModel_PointsListModel_ListId",
            table: "PointModel",
            column: "ListId",
            principalTable: "PointsListModel",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
