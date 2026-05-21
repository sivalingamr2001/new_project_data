using DataEngine.Abstraction.Interfaces;
using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class DatabaseExecutionStep(IQueryCommandExecutor queryCommandExecutor) : IQueryExecutionStep
{
    private readonly IQueryCommandExecutor _queryCommandExecutor = queryCommandExecutor;

    public async ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        context.Result = await _queryCommandExecutor.ExecuteAsync(context, cancellationToken);
    }
}
