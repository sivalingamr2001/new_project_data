using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class FilterCompilationStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (context.Request.Filters is { Count: > 0 }
            && context.QueryDefinition?.AllowFiltering is false)
        {
            throw new QueryExecutionStepException(
                $"Query '{context.QueryDefinition?.Id ?? context.Request.QueryId?.ToString() ?? "raw"}' does not allow filtering.");
        }

        return ValueTask.CompletedTask;
    }
}
