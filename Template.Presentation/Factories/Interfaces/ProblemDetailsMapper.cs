using Microsoft.AspNetCore.Mvc;
using Template.Application.DTOs;
using Template.Presentation.Factories.Implementations;

namespace Template.Presentation.Factories.Interfaces;

public class ProblemDetailsMapper : IProblemDetailsMapper
{
    public ObjectResult? Map(
        Result result, string? title = null) =>
        Map(result.StatusCode, result.ErrorMessage, title);

    public ObjectResult? Map<T>(
        Result<T> result, string? title = null) where T : class =>
        Map(result.StatusCode, result.ErrorMessage, title);

    private static ObjectResult? Map(
        StatusCode statusCode, string? detail, string? title = null)
    {
        var problemDetail = new ProblemDetails()
        {
            Detail = detail,
        };

        switch (statusCode)
        {
            case StatusCode.SUCCESS:
                return null;
            case StatusCode.NOT_FOUND:
                problemDetail.Status = StatusCodes.Status404NotFound;
                problemDetail.Title =
                    !string.IsNullOrWhiteSpace(title) ?
                    title :
                    "Element was not found";
                break;
            case StatusCode.ERROR:
            default:
                problemDetail = new ProblemDetails()
                {
                    Title = "Internal server error",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = "Internal server error."
                };
                break;
        }

        return new ObjectResult(problemDetail)
        {
            StatusCode = problemDetail.Status
        };
    }
}
