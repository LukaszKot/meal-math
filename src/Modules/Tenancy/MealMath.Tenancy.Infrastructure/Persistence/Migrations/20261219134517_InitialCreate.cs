using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MealMath.Tenancy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219134517_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF DATABASE_PRINCIPAL_ID(N'id-meal-math-api') IS NOT NULL
            BEGIN
                EXEC (N'ALTER ROLE db_datareader ADD MEMBER [id-meal-math-api]');
                EXEC (N'ALTER ROLE db_datawriter ADD MEMBER [id-meal-math-api]');
            END
            IF DATABASE_PRINCIPAL_ID(N'id-meal-math-jobs') IS NOT NULL
            BEGIN
                EXEC (N'ALTER ROLE db_datareader ADD MEMBER [id-meal-math-jobs]');
                EXEC (N'ALTER ROLE db_datawriter ADD MEMBER [id-meal-math-jobs]');
            END
            """);

        migrationBuilder.EnsureSchema(
            name: "tenancy");

        migrationBuilder.CreateTable(
            name: "Tenants",
            schema: "tenancy",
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
            schema: "tenancy",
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
                    principalSchema: "tenancy",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TenantSettings",
            schema: "tenancy",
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
                    principalSchema: "tenancy",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserProfiles",
            schema: "tenancy",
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
                    principalSchema: "tenancy",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TenantMemberships",
            schema: "tenancy",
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
                    principalSchema: "tenancy",
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TenantMemberships_UserProfiles_UserId",
                    column: x => x.UserId,
                    principalSchema: "tenancy",
                    principalTable: "UserProfiles",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_MealSlots_TenantId",
            schema: "tenancy",
            table: "MealSlots",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_TenantMemberships_UserId",
            schema: "tenancy",
            table: "TenantMemberships",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserProfiles_TenantId",
            schema: "tenancy",
            table: "UserProfiles",
            column: "TenantId");

        migrationBuilder.Sql("""
            IF OBJECT_ID(N'[mealmath].[__EFMigrationsHistory]', N'U') IS NOT NULL
                DROP TABLE [mealmath].[__EFMigrationsHistory];
            IF SCHEMA_ID(N'mealmath') IS NOT NULL
                AND NOT EXISTS (SELECT 1 FROM sys.objects WHERE schema_id = SCHEMA_ID(N'mealmath'))
                EXEC (N'DROP SCHEMA [mealmath]');
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MealSlots",
            schema: "tenancy");

        migrationBuilder.DropTable(
            name: "TenantMemberships",
            schema: "tenancy");

        migrationBuilder.DropTable(
            name: "TenantSettings",
            schema: "tenancy");

        migrationBuilder.DropTable(
            name: "UserProfiles",
            schema: "tenancy");

        migrationBuilder.DropTable(
            name: "Tenants",
            schema: "tenancy");

        migrationBuilder.Sql("""
            IF DATABASE_PRINCIPAL_ID(N'id-meal-math-jobs') IS NOT NULL
            BEGIN
                EXEC (N'ALTER ROLE db_datawriter DROP MEMBER [id-meal-math-jobs]');
                EXEC (N'ALTER ROLE db_datareader DROP MEMBER [id-meal-math-jobs]');
            END
            IF DATABASE_PRINCIPAL_ID(N'id-meal-math-api') IS NOT NULL
            BEGIN
                EXEC (N'ALTER ROLE db_datawriter DROP MEMBER [id-meal-math-api]');
                EXEC (N'ALTER ROLE db_datareader DROP MEMBER [id-meal-math-api]');
            END
            """);
    }
}
