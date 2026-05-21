namespace DataEngine.Abstraction.Results;

public sealed record Result<T>
{
    public bool Success { get; init; }

    public T? Value { get; init; }

    public string? Error { get; init; }
}
