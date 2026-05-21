using DataEngine.Abstraction.Results;

namespace DataEngine.Abstraction.Interfaces;

public interface ISqlSecurityValidator
{
    ValueTask<Result<bool>> ValidateAsync(string sql, CancellationToken cancellationToken = default);
}