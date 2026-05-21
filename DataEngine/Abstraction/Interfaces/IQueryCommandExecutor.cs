using DataEngine.Abstraction.Contracts;
using DataEngine.Core.Execution;

namespace DataEngine.Abstraction.Interfaces;

public interface IQueryCommandExecutor
{
    Task<QueryExecutionResult> ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken = default);
}
