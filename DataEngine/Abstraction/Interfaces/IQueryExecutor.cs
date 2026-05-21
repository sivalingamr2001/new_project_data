using DataEngine.Abstraction.Contracts;
using DataEngine.Abstraction.Results;

namespace DataEngine.Abstraction.Interfaces;

public interface IQueryExecutor
{
    Task<Result<QueryExecutionResult>> ExecuteAsync(ExecuteQueryRequest request, CancellationToken cancellationToken);
}
