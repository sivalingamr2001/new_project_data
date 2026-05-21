using System.Text.RegularExpressions;
using DataEngine.Core.Execution;

namespace DataEngine.Core.Pipeline;

public sealed partial class QueryTemplateCompilationStep : IQueryExecutionStep
{
    public ValueTask ExecuteAsync(
        QueryExecutionContext context,
        CancellationToken cancellationToken)
    {
        var sql = context.QueryDefinition?.Sql;
        if (string.IsNullOrWhiteSpace(sql))
        {
            throw new QueryExecutionStepException("No SQL template was available.");
        }

        context.RequiredParameters.Clear();

        context.CompiledSql = TemplateParameterRegex().Replace(
            sql,
            match =>
            {
                var parameterName = match.Groups["name"].Value;
                context.RequiredParameters.Add(parameterName);
                return $"@{parameterName}";
            });

        return ValueTask.CompletedTask;
    }

    [GeneratedRegex(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}", RegexOptions.Compiled)]
    private static partial Regex TemplateParameterRegex();
}
