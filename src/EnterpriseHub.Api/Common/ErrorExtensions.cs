using EnterpriseHub.Application.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Common
{
    public static class ErrorExtensions
    {
        public static ProblemHttpResult ToProblem(this Error error)
        {
            var statusCode = error.Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            return TypedResults.Problem(
                statusCode: statusCode,
                detail: error.Description,
                extensions: new Dictionary<string, object?> { ["code"] = error.Code });
        }
    }
}
