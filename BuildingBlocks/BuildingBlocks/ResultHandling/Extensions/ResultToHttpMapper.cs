using BuildingBlocks.ResultHandling.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.ResultHandling.Extensions
{
    public static class ResultToHttpMapper
    {
        public static IActionResult Map<T>(Result<T> result)
        {
            return result.IsSuccess
                ? new OkObjectResult(result.Value)
                : MapError(result.Error!);
        }

        public static IActionResult Map(Result result, bool returnOkResult = false)
        {
            return result.IsSuccess
                ? (returnOkResult
                    ? new OkResult()
                    : new NoContentResult())
                : MapError(result.Error!);
        }

        private static IActionResult MapError(Error error)
        {
            var statusCode = MapStatusCode(error.Code);

            var problemDetails = new ProblemDetails
            {
                Title = GetTitle(error.Code),
                Status = statusCode,
                Detail = error.Message,
                Type = $"https://httpstatuses.com/{statusCode}"
            };

            return new ObjectResult(problemDetails)
            {
                StatusCode = statusCode
            };
        }

        private static int MapStatusCode(ErrorCode code) => code switch
        {
            ErrorCode.NotFound => StatusCodes.Status404NotFound,
            ErrorCode.Validation => StatusCodes.Status400BadRequest,
            ErrorCode.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCode.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCode.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        private static string GetTitle(ErrorCode code) => code switch
        {
            ErrorCode.NotFound => "Resource not found",
            ErrorCode.Validation => "Validation failed",
            ErrorCode.Unauthorized => "Unauthorized",
            ErrorCode.Forbidden => "Access denied",
            ErrorCode.Conflict => "Conflict occurred",
            _ => "Internal server error"
        };
    }
}
