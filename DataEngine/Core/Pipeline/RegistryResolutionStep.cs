using DataEngine.Abstraction.Interfaces;
using DataEngine.Abstraction.Models;
using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class RegistryResolutionStep(IQueryRegistry queryRegistry) : IQueryExecutionStep
{
    private readonly IQueryRegistry _queryRegistry = queryRegistry;

    public async ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(context.Request.RawSql))
        {
            context.QueryDefinition = new QueryDefinition(
                Id: "raw",
                Name: "Raw SQL Query",
                Description: "Ad-hoc SQL submitted directly by the caller.",
                Sql: context.Request.RawSql,
                Cacheable: false,
                CacheDuration: null,
                AllowFiltering: false,
                AllowSorting: false,
                AllowStreaming: true,
                Parameters: []);
            return;
        }

        if (!context.Request.QueryId.HasValue)
        {
            throw new QueryExecutionStepException("A QueryId is required when RawSql is not provided.");
        }

        var definition = await _queryRegistry.GetAsync(context.Request.QueryId.Value, cancellationToken);
        if (definition is null)
        {
            throw new QueryExecutionStepException(
                $"Query '{context.Request.QueryId.Value}' was not found.");
        }

        context.QueryDefinition = definition;
    }
}
