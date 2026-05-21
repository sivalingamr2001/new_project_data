namespace DataEngine.Abstraction.Contracts;

public sealed record QueryFilter(string Field, QueryFilterOperator Operator, object? Value);
