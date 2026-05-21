using System.Text.RegularExpressions;
using DataEngine.Abstraction.Models;

namespace DataEngine.Core.Registry;

internal static partial class QueryTemplateParameterParser
{
    public static IReadOnlyCollection<QueryParameterDefinition> Parse(string sqlTemplate)
    {
        var parameters = new Dictionary<string, QueryParameterDefinition>(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in TemplateParameterRegex().Matches(sqlTemplate))
        {
            var name = match.Groups["name"].Value;
            if (parameters.ContainsKey(name))
            {
                continue;
            }

            parameters[name] = new QueryParameterDefinition(
                Name: name,
                ParameterType: typeof(object),
                Required: true);
        }

        return parameters.Values.ToArray();
    }

    [GeneratedRegex(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}", RegexOptions.Compiled)]
    private static partial Regex TemplateParameterRegex();
}
