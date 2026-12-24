using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MealMath.Catalog.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261221152801_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "catalog");

        migrationBuilder.CreateTable(
            name: "Ingredients",
            schema: "catalog",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, collation: "SQL_Latin1_General_CP1_CI_AS"),
                BaseUnit = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                UnitsPerPiece = table.Column<decimal>(type: "decimal(9,3)", precision: 9, scale: 3, nullable: true),
                ArchivedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                Carbs100 = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                Fat100 = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                Kcal100 = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false),
                Protein100 = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingredients", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_TenantId_Name",
            schema: "catalog",
            table: "Ingredients",
            columns: new[] { "TenantId", "Name" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Ingredients",
            schema: "catalog");
    }
}
