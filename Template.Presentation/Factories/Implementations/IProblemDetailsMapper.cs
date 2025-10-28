using Microsoft.AspNetCore.Mvc;
using Template.Application.DTOs;

namespace Template.Presentation.Factories.Implementations;

public interface IProblemDetailsMapper
{
    /// <summary>
    /// Map <see cref="Result"/> to <see cref="ObjectResult"/> which contains 
    /// a <see cref="ProblemDetails"/> instance.
    /// </summary>
    /// <param name="result"></param>
    /// <param name="title"></param>
    /// <returns>
    /// <see cref="ObjectResult"/> if map is done 
    /// properly; null otherwise
    /// </returns>
    public ObjectResult? Map(
        Result result, string? title = null);

    /// <summary>
    /// Map <see cref="Result{T}"/> to <see cref="ObjectResult"/> which contains 
    /// a <see cref="ProblemDetails"/> instance.
    /// </summary>
    /// <param name="result"></param>
    /// <param name="title"></param>
    /// <returns>
    /// <see cref="ObjectResult"/> if map is done 
    /// properly; null otherwise
    /// </returns>
    public ObjectResult? Map<T>(
        Result<T> result, string? title = null) where T : class;
}
