using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public interface IQueryExecutionStep
{
    ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken);
}
