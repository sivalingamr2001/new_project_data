using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class SortingCompilationStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (context.Request.Sorting is not null
            && context.QueryDefinition?.AllowSorting is false)
        {
            throw new QueryExecutionStepException(
                $"Query '{context.QueryDefinition?.Id ?? context.Request.QueryId?.ToString() ?? "raw"}' does not allow sorting.");
        }

        return ValueTask.CompletedTask;
    }
}
