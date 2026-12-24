using System.Net;

using MealMath.IntegrationTests.Catalog;
using MealMath.SharedKernel.ValueObjects;

using Microsoft.Data.SqlClient;

namespace MealMath.IntegrationTests.Tenancy;

public class TenantDeletionTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task Deleting_me_removes_every_row_of_my_tenant_and_no_other()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var tenantA = await fixture.SignInAsync(userA);
        var tenantB = await fixture.SignInAsync(userB);
        await IngredientApi.CreateAsync(fixture, userA, IngredientApi.Egg);
        await IngredientApi.CreateAsync(fixture, userB, IngredientApi.Egg);

        var response = await DeleteMeAsync(await fixture.ValidTokenAsync(userA.ToString()));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var rowsOfA = await RowsPerTableAsync(tenantA);
        var rowsOfB = await RowsPerTableAsync(tenantB);
        Assert.Superset(
            new HashSet<string> { "tenancy.Tenants", "[tenancy].[UserProfiles]", "[tenancy].[TenantMemberships]", "[tenancy].[TenantSettings]", "[tenancy].[MealSlots]", "[catalog].[Ingredients]" },
            rowsOfA.Keys.ToHashSet());
        Assert.All(rowsOfA, table => Assert.Equal(0, table.Value));
        Assert.All(rowsOfB, table => Assert.True(table.Value > 0, $"{table.Key} lost tenant B's rows"));
    }

    [Fact]
    public async Task After_deleting_me_the_next_request_provisions_a_new_tenant()
    {
        var userId = Guid.NewGuid();
        var deletedTenant = await fixture.SignInAsync(userId);
        await DeleteMeAsync(await fixture.ValidTokenAsync(userId.ToString()));

        var newTenant = await fixture.SignInAsync(userId);

        Assert.NotEqual(deletedTenant, newTenant);
    }

    [Fact]
    public async Task Without_a_token_returns_401()
    {
        using var client = fixture.CreateClient();

        var response = await client.DeleteAsync("/api/v1/me", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<HttpResponseMessage> DeleteMeAsync(string accessToken)
    {
        using var client = fixture.CreateClient(accessToken);

        return await client.DeleteAsync("/api/v1/me", TestContext.Current.CancellationToken);
    }

    private async Task<Dictionary<string, int>> RowsPerTableAsync(TenantId tenantId)
    {
        await using var connection = new SqlConnection(fixture.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);

        var rows = new Dictionary<string, int>
        {
            ["tenancy.Tenants"] = await CountAsync(connection, "SELECT COUNT(*) FROM [tenancy].[Tenants] WHERE [Id] = @tenantId", tenantId),
        };
        foreach (var table in await TenantOwnedTablesAsync(connection))
        {
            rows[table] = await CountAsync(connection, $"SELECT COUNT(*) FROM {table} WHERE [TenantId] = @tenantId", tenantId);
        }

        return rows;
    }

    private static async Task<List<string>> TenantOwnedTablesAsync(SqlConnection connection)
    {
        await using var command = new SqlCommand(
            "SELECT QUOTENAME(TABLE_SCHEMA) + '.' + QUOTENAME(TABLE_NAME) FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TenantId'",
            connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);

        var tables = new List<string>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            tables.Add(reader.GetString(0));
        }

        return tables;
    }

    private static async Task<int> CountAsync(SqlConnection connection, string sql, TenantId tenantId)
    {
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@tenantId", tenantId.Value);

        return Convert.ToInt32(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken));
    }
}
