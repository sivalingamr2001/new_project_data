using System.Data.Common;
using DataEngine.Abstraction.Interfaces;
using Npgsql;

namespace DataEngine.Infrastructure.Database;

public sealed class PostgreSqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public PostgreSqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public ValueTask<DbConnection> CreateAsync(CancellationToken cancellationToken = default)
    {
        DbConnection connection = new NpgsqlConnection(_connectionString);
        return ValueTask.FromResult(connection);
    }
}
