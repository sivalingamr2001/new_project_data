using System.Data.Common;

namespace DataEngine.Abstraction.Interfaces;

public interface IDbConnectionFactory
{
    ValueTask<DbConnection> CreateAsync(CancellationToken cancellationToken = default);
}