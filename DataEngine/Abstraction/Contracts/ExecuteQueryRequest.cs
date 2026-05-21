namespace DataEngine.Abstraction.Contracts;

public sealed record ExecuteQueryRequest(
    int? QueryId,
    string? RawSql,
    IReadOnlyDictionary<string, object?> Parameters,
    QueryPagination Pagination,
    QuerySorting? Sorting,
    IReadOnlyCollection<QueryFilter>? Filters,
    string? Timezone,
    bool EnableCaching,
    bool IncludeReferenceLabels,
    string? SearchText);
