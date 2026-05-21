using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class CacheLookupStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        return ValueTask.CompletedTask;
    }
}
