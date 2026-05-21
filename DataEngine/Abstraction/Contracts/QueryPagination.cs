namespace DataEngine.Abstraction.Contracts;

public sealed record QueryPagination(int Offset, int Limit)
{
    public static QueryPagination Default { get; } = new(0, 100);
}
