namespace DataEngine.Abstraction.Models;

public sealed record QueryParameterDefinition(
    string Name,
    Type ParameterType,
    bool Required);
