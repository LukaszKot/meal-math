using MealMath.Catalog.Application;
using MealMath.Catalog.Domain.Aggregates;
using MealMath.Catalog.Domain.ValueObjects;
using MealMath.Persistence;
using MealMath.SharedKernel;

using Microsoft.EntityFrameworkCore;

namespace MealMath.Catalog.Infrastructure.Persistence;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options, TenantContext tenantContext)
    : TenantScopedDbContext(options, tenantContext), ICatalogDbContext
{
    public const string Schema = "catalog";

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<IngredientId>().HaveConversion<IngredientIdConverter>();
        configurationBuilder.Properties<UnitsPerPiece>().HaveConversion<UnitsPerPieceConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Ingredient>(ingredient =>
        {
            ingredient.Property(i => i.Id).ValueGeneratedNever();
            ingredient.Property(i => i.Name).HasMaxLength(IngredientName.MaxLength).UseCollation("SQL_Latin1_General_CP1_CI_AS");
            ingredient.HasIndex(i => new { i.TenantId, i.Name }).IsUnique();
            ingredient.Property(i => i.BaseUnit).HasConversion<string>().HasMaxLength(32);
            ingredient.ComplexProperty(i => i.Per100, per100 =>
            {
                per100.Property(n => n.Kcal).HasColumnName("Kcal100").HasPrecision(7, 2);
                per100.Property(n => n.ProteinG).HasColumnName("Protein100").HasPrecision(7, 2);
                per100.Property(n => n.CarbsG).HasColumnName("Carbs100").HasPrecision(7, 2);
                per100.Property(n => n.FatG).HasColumnName("Fat100").HasPrecision(7, 2);
            });
            ingredient.Property(i => i.UnitsPerPiece).HasPrecision(9, 3);
        });

        base.OnModelCreating(modelBuilder);
    }
}
