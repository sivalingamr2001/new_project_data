using System.Data.Common;
using System.Diagnostics;
using DataEngine.Abstraction.Contracts;
using DataEngine.Abstraction.Models;

namespace DataEngine.Core.Execution;

public sealed class QueryExecutionContext
{
    public required ExecuteQueryRequest Request { get; init; }

    public QueryDefinition? QueryDefinition { get; set; }

    public string? CompiledSql { get; set; }

    public HashSet<string> RequiredParameters { get; } = new(StringComparer.OrdinalIgnoreCase);

    public List<DbParameter> Parameters { get; } = [];

    public QueryExecutionResult? Result { get; set; }

    public bool CacheHit { get; set; }

    public Stopwatch Stopwatch { get; } = Stopwatch.StartNew();
}
