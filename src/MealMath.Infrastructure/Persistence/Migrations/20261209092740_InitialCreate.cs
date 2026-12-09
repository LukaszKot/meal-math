using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MealMath.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261209092740_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Platform creates these users but grants them no role (PA-281).
        // Local and test databases have no such users.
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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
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
