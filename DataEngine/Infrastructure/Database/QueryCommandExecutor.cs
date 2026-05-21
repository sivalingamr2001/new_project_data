using DataEngine.Abstraction.Contracts;
using DataEngine.Abstraction.Interfaces;
using DataEngine.Core.Execution;

namespace DataEngine.Infrastructure.Database;

public sealed class QueryCommandExecutor(IDbConnectionFactory connectionFactory) : IQueryCommandExecutor
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    public async Task<QueryExecutionResult> ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(context.CompiledSql))
        {
            throw new InvalidOperationException("Compiled SQL was not available.");
        }

        await using var connection = await _connectionFactory.CreateAsync(cancellationToken);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = context.CompiledSql;

        foreach (var parameter in context.Parameters)
        {
            command.Parameters.Add(parameter);
        }

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var rows = new List<IReadOnlyDictionary<string, object?>>();

        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new Dictionary<string, object?>(reader.FieldCount, StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] =
                    await reader.IsDBNullAsync(i, cancellationToken)
                        ? null
                        : reader.GetValue(i);
            }

            rows.Add(row);
        }

        return new QueryExecutionResult(
            Rows: rows,
            TotalCount: rows.Count,
            ExecutionDuration: context.Stopwatch.Elapsed,
            FromCache: context.CacheHit);
    }
}
