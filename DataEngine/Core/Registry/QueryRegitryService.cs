using System.Globalization;
using DataEngine.Abstraction.Interfaces;
using DataEngine.Abstraction.Models;

namespace DataEngine.Core.Registry;

public sealed class QueryRegitryService(IDbConnectionFactory connectionFactory) : IQueryRegistry
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    public async ValueTask<QueryDefinition?> GetAsync(
        int queryId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.CreateAsync(cancellationToken);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                query_number,
                query_text,
                description
            FROM query_definitions
            WHERE query_number = @query_number
            """;

        var queryIdParameter = command.CreateParameter();
        queryIdParameter.ParameterName = "@query_number";
        queryIdParameter.Value = queryId;
        command.Parameters.Add(queryIdParameter);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        var queryNumber = reader.GetInt32(0);
        var queryText = reader.GetString(1);
        var description = reader.GetString(2);

        return new QueryDefinition(
            Id: queryNumber.ToString(CultureInfo.InvariantCulture),
            Name: $"Query {queryNumber}",
            Description: description,
            Sql: queryText,
            Cacheable: false,
            CacheDuration: null,
            AllowFiltering: false,
            AllowSorting: false,
            AllowStreaming: true,
            Parameters: QueryTemplateParameterParser.Parse(queryText));
    }
}
