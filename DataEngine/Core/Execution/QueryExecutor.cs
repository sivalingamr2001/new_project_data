using DataEngine.Abstraction.Contracts;
using DataEngine.Abstraction.Interfaces;
using DataEngine.Abstraction.Results;
using DataEngine.Core.Pipeline;

namespace DataEngine.Core.Execution;

public sealed class QueryExecutor(QueryExecutionPipeline pipeline) : IQueryExecutor
{
    private readonly QueryExecutionPipeline _pipeline = pipeline;

    public async Task<Result<QueryExecutionResult>> ExecuteAsync(
        ExecuteQueryRequest request,
        CancellationToken cancellationToken)
    {
        var context = new QueryExecutionContext
        {
            Request = request
        };

        try
        {
            await _pipeline.ExecuteAsync(context, cancellationToken);

            if (context.Result is null)
            {
                return new Result<QueryExecutionResult>
                {
                    Success = false,
                    Error = "The execution pipeline completed without producing a result."
                };
            }

            return new Result<QueryExecutionResult>
            {
                Success = true,
                Value = context.Result
            };
        }
        catch (QueryExecutionStepException exception)
        {
            return new Result<QueryExecutionResult>
            {
                Success = false,
                Error = exception.Message
            };
        }
        catch (Exception exception)
        {
            return new Result<QueryExecutionResult>
            {
                Success = false,
                Error = exception.Message
            };
        }
        finally
        {
            if (context.Stopwatch.IsRunning)
            {
                context.Stopwatch.Stop();
            }
        }
    }
}
