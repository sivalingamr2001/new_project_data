namespace DataEngine.Abstraction.Models;

public sealed record QueryDefinition(
    string Id,
    string Name,
    string Description,
    string Sql,
    bool Cacheable,
    TimeSpan? CacheDuration,
    bool AllowFiltering,
    bool AllowSorting,
    bool AllowStreaming,
    IReadOnlyCollection<QueryParameterDefinition> Parameters);
