using DataEngine.Abstraction.Interfaces;
using DataEngine.Core.Execution;
using DataEngine.Core.Pipeline;
using DataEngine.Core.Registry;
using DataEngine.Infrastructure.Database;
using Microsoft.Extensions.DependencyInjection;

namespace DataEngine.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddQueryEngineInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddSingleton<IDbConnectionFactory>(
            _ => new PostgreSqlConnectionFactory(connectionString));

        services.AddScoped<IQueryRegistry, QueryRegitryService>();
        services.AddScoped<IQueryCommandExecutor, QueryCommandExecutor>();
        services.AddScoped<IQueryExecutionStep, ValidationStep>();
        services.AddScoped<IQueryExecutionStep, RegistryResolutionStep>();
        services.AddScoped<IQueryExecutionStep, QueryTemplateCompilationStep>();
        services.AddScoped<IQueryExecutionStep, SqlSecurityStep>();
        services.AddScoped<IQueryExecutionStep, FilterCompilationStep>();
        services.AddScoped<IQueryExecutionStep, SortingCompilationStep>();
        services.AddScoped<IQueryExecutionStep, PaginationCompilationStep>();
        services.AddScoped<IQueryExecutionStep, ParameterBindingStep>();
        services.AddScoped<IQueryExecutionStep, CacheLookupStep>();
        services.AddScoped<IQueryExecutionStep, DatabaseExecutionStep>();
        services.AddScoped<IQueryExecutionStep, EnrichmentStep>();
        services.AddScoped<IQueryExecutionStep, TimezoneStep>();
        services.AddScoped<IQueryExecutionStep, ReferenceExpansionStep>();
        services.AddScoped<IQueryExecutionStep, TelemetryStep>();
        services.AddScoped<QueryExecutionPipeline>();
        services.AddScoped<IQueryExecutor, QueryExecutor>();

        return services;
    }
}
