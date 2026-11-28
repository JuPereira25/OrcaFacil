using Microsoft.Extensions.Configuration;
using Npgsql;
using Xunit;

namespace OrcaFacil.Tests;
public class DatabaseConnectionTests
{
    [Fact]
    public async Task connectPostgreSQL()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<DatabaseConnectionTests>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration
            .GetConnectionString("AppDbContext");

        Assert.False(string.IsNullOrWhiteSpace(connectionString));
        
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        Assert.Equal(
            System.Data.ConnectionState.Open,
            connection.State
        );

    }
}
