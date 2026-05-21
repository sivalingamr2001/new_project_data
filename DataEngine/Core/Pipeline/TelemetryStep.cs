using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed class TelemetryStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (context.Stopwatch.IsRunning)
        {
            context.Stopwatch.Stop();
        }

        return ValueTask.CompletedTask;
    }
}
