using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MealMath.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261218213306_AddTenancy : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "mealmath");

        migrationBuilder.CreateTable(
            name: "Tenants",
            schema: "mealmath",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                TimeZone = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tenants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MealSlots",
            schema: "mealmath",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MealSlots", x => x.Id);
                table.ForeignKey(
                    name: "FK_MealSlots_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalSchema: "mealmath",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TenantSettings",
            schema: "mealmath",
            columns: table => new
            {
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                LookAheadDays = table.Column<int>(type: "int", nullable: false),
                ExpiryWarningDays = table.Column<int>(type: "int", nullable: false),
                LeftoverDefaultDays = table.Column<int>(type: "int", nullable: false),
                ReminderTimeOfDay = table.Column<TimeOnly>(type: "time", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TenantSettings", x => x.TenantId);
                table.ForeignKey(
                    name: "FK_TenantSettings_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalSchema: "mealmath",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserProfiles",
            schema: "mealmath",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserProfiles_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalSchema: "mealmath",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TenantMemberships",
            schema: "mealmath",
            columns: table => new
            {
                TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Role = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TenantMemberships", x => new { x.TenantId, x.UserId });
                table.ForeignKey(
                    name: "FK_TenantMemberships_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalSchema: "mealmath",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TenantMemberships_UserProfiles_UserId",
                    column: x => x.UserId,
                    principalSchema: "mealmath",
                    principalTable: "UserProfiles",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_MealSlots_TenantId",
            schema: "mealmath",
            table: "MealSlots",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_TenantMemberships_UserId",
            schema: "mealmath",
            table: "TenantMemberships",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserProfiles_TenantId",
            schema: "mealmath",
            table: "UserProfiles",
            column: "TenantId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MealSlots",
            schema: "mealmath");

        migrationBuilder.DropTable(
            name: "TenantMemberships",
            schema: "mealmath");

        migrationBuilder.DropTable(
            name: "TenantSettings",
            schema: "mealmath");

        migrationBuilder.DropTable(
            name: "UserProfiles",
            schema: "mealmath");

        migrationBuilder.DropTable(
            name: "Tenants",
            schema: "mealmath");
    }
}
