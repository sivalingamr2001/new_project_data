using DataEngine.Core.Pipeline;

namespace DataEngine.Core.Execution;

public sealed class QueryExecutionPipeline(IEnumerable<IQueryExecutionStep> steps)
{
    private readonly IReadOnlyList<IQueryExecutionStep> _steps = steps.ToArray();

    public async ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        foreach (var step in _steps)
        {
            await step.ExecuteAsync(context, cancellationToken);
        }
    }
}
