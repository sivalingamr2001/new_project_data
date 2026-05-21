namespace DataEngine.Abstraction.Contracts;

public sealed record QueryExecutionResult(
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows,
    long TotalCount,
    TimeSpan ExecutionDuration,
    bool FromCache);
