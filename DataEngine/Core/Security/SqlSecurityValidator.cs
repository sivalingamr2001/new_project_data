using DataEngine.Abstraction.Interfaces;
using DataEngine.Abstraction.Results;

namespace DataEngine.Core.Security;

public class SqlSecurityValidator : ISqlSecurityValidator
{
    private static readonly string[] ForbiddenKeywords =

    [

        "INSERT",

        "UPDATE",

        "DELETE",

        "DROP",

        "ALTER",

        "TRUNCATE"

    ];

    public ValueTask<Result<bool>> ValidateAsync(

        string sql,

        CancellationToken cancellationToken = default)

    {

        foreach (var keyword in ForbiddenKeywords)

        {

            if (sql.Contains(keyword, StringComparison.OrdinalIgnoreCase))

            {

                return ValueTask.FromResult(

                    new Result<bool>

                    {

                        Success = false,

                        Error = $"Forbidden SQL keyword detected: {keyword}"

                    });

            }

        }

        return ValueTask.FromResult(

            new Result<bool>

            {

                Success = true,

                Value = true

            });

    }
}
