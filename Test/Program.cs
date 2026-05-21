using System.Diagnostics;
using DataEngine.Abstraction.Contracts;
using DataEngine.Core.Execution;
using DataEngine.Core.Pipeline;
using DataEngine.Core.Registry;
using DataEngine.Core.Security;
using DataEngine.Infrastructure.Database;

var connectionString =
    Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
    ?? "Host=localhost;Database=DataEngine;Username=postgres;Password=postgres";

var connectionFactory = new PostgreSqlConnectionFactory(connectionString);
var queryRegistry = new QueryRegitryService(connectionFactory);
var sqlSecurityValidator = new SqlSecurityValidator();
var commandExecutor = new QueryCommandExecutor(connectionFactory);

var pipeline = new QueryExecutionPipeline(
    [
        new ValidationStep(),
        new RegistryResolutionStep(queryRegistry),
        new QueryTemplateCompilationStep(),
        new SqlSecurityStep(sqlSecurityValidator),
        new FilterCompilationStep(),
        new SortingCompilationStep(),
        new PaginationCompilationStep(),
        new ParameterBindingStep(),
        new CacheLookupStep(),
        new DatabaseExecutionStep(commandExecutor),
        new EnrichmentStep(),
        new TimezoneStep(),
        new ReferenceExpansionStep(),
        new TelemetryStep()
    ]);

var queryExecutor = new QueryExecutor(pipeline);

var request = new ExecuteQueryRequest(
    QueryId: 1,
    RawSql: null,
    Parameters: new Dictionary<string, object?>
    {
        ["active"] = true
    },
    Pagination: QueryPagination.Default,
    Sorting: null,
    Filters: null,
    Timezone: null,
    EnableCaching: false,
    IncludeReferenceLabels: false,
    SearchText: null);

try
{
    var stopwatch = Stopwatch.StartNew();
    var result = await queryExecutor.ExecuteAsync(request, CancellationToken.None);
    stopwatch.Stop();

    if (!result.Success)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Query execution failed");
        Console.WriteLine($"Error: {result.Error}");
        Console.ResetColor();
        return;
    }

    var rows = result.Value?.Rows ?? Array.Empty<IReadOnlyDictionary<string, object?>>();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Query executed successfully");
    Console.ResetColor();

    Console.WriteLine($"Rows Returned : {rows.Count}");
    Console.WriteLine($"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
    Console.WriteLine($"Pipeline Time : {result.Value?.ExecutionDuration.TotalMilliseconds:F2} ms");
    Console.WriteLine();

    foreach (var row in rows)
    {
        foreach (var column in row)
        {
            Console.Write($"{column.Key}: {column.Value}    ");
        }

        Console.WriteLine();
    }
}
catch (Exception exception)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Unhandled exception occurred");
    Console.WriteLine(exception);
    Console.ResetColor();
}
