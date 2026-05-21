using DataEngine.Abstraction.Models;

namespace DataEngine.Abstraction.Interfaces;

public interface IQueryRegistry
{
    ValueTask<QueryDefinition?> GetAsync(
        int queryId,
        CancellationToken cancellationToken = default);
}
