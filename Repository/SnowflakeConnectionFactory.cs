using System.Data;
using Contracts;
using Snowflake.Data.Client;

namespace Repository;

public class SnowflakeConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SnowflakeConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connection = new SnowflakeDbConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }
}