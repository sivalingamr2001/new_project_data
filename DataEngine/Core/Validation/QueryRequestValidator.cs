using DataEngine.Abstraction.Contracts;
using DataEngine.Abstraction.Results;

namespace DataEngine.Core.Validation;

public sealed class QueryRequestValidator
{
    public static Result<bool> Validate(ExecuteQueryRequest request)
    {
        var hasQueryId = request.QueryId.HasValue;
        var hasRawSql = !string.IsNullOrWhiteSpace(request.RawSql);

        if (hasQueryId == hasRawSql)
        {
            return new Result<bool>
            {
                Success = false,
                Error = "Provide exactly one of QueryId or RawSql."
            };
        }

        if (request.Pagination.Limit <= 0)
        {
            return new Result<bool>
            {
                Success = false,
                Error = "Pagination limit must be greater than zero."
            };
        }

        if (request.Pagination.Offset < 0)
        {
            return new Result<bool>
            {
                Success = false,
                Error = "Pagination offset cannot be negative."
            };
        }

        return new Result<bool>
        {
            Success = true,
            Value = true
        };
    }
}
