using Microsoft.Data.SqlClient;

namespace MealMath.Infrastructure.Tests;

public class SqlAuthenticationTests
{
    [Fact]
    public void Managed_identity_authentication_is_available() =>
        Assert.NotNull(SqlAuthenticationProvider.GetProvider(SqlAuthenticationMethod.ActiveDirectoryManagedIdentity));
}
