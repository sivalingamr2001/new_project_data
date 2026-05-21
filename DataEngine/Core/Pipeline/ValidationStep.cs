using DataEngine.Abstraction.Results;
using DataEngine.Core.Execution;
using DataEngine.Core.Validation;

namespace DataEngine.Core.Pipeline;

public sealed class ValidationStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        var validation = QueryRequestValidator.Validate(context.Request);
        if (!validation.Success)
        {
            throw new QueryExecutionStepException(validation.Error ?? "Request validation failed.");
        }

        return ValueTask.CompletedTask;
    }
}
