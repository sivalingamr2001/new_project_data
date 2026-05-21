using DataEngine.Abstraction.Interfaces;
using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class SqlSecurityStep(ISqlSecurityValidator sqlSecurityValidator) : IQueryExecutionStep
{
    private readonly ISqlSecurityValidator _sqlSecurityValidator = sqlSecurityValidator;

    public async ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        var sql = context.CompiledSql ?? context.QueryDefinition?.Sql;
        if (string.IsNullOrWhiteSpace(sql))
        {
            throw new QueryExecutionStepException("No SQL was available for execution.");
        }

        var validation = await _sqlSecurityValidator.ValidateAsync(sql, cancellationToken);
        if (!validation.Success)
        {
            throw new QueryExecutionStepException(validation.Error ?? "SQL validation failed.");
        }
    }
}
