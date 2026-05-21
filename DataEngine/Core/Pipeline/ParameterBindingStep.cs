using System.Data.Common;
using DataEngine.Core.Execution;
using Npgsql;

namespace DataEngine.Core.Pipeline;

public sealed class ParameterBindingStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(context.CompiledSql))
        {
            throw new QueryExecutionStepException("Compiled SQL was not available for parameter binding.");
        }

        context.Parameters.Clear();

        foreach (var parameterName in context.RequiredParameters)
        {
            if (!context.Request.Parameters.ContainsKey(parameterName))
            {
                throw new QueryExecutionStepException(
                    $"Missing required query parameter '{parameterName}'.");
            }
        }

        foreach (var parameter in context.Request.Parameters)
        {
            var name = NormalizeParameterName(parameter.Key);
            var dbParameter = new NpgsqlParameter
            {
                ParameterName = name,
                Value = parameter.Value ?? DBNull.Value
            };

            context.Parameters.Add(dbParameter);
        }

        return ValueTask.CompletedTask;
    }

    private static string NormalizeParameterName(string parameterName)
    {
        if (string.IsNullOrWhiteSpace(parameterName))
        {
            throw new QueryExecutionStepException("Query parameter names cannot be empty.");
        }

        return parameterName.StartsWith('@') ? parameterName : $"@{parameterName}";
    }
}
