using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using Template.Application.DTOs;
using Template.Application.Services.Interfaces;
using Template.Domain.Models;
using Template.Presentation.Factories.Implementations;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Presentation.Controllers;

/// <summary>
/// Controller base with a basic CRUD implemented
/// </summary>
[Controller]
public abstract class CrudControllerBase<TRequest, TResponse, TEntity, TFilters> : 
    ControllerBase
    where TRequest : BaseRequest
    where TResponse : BaseResponse
    where TEntity : BaseModel
    where TFilters : BaseFilters
{
    protected readonly IBaseService<TRequest, TResponse, TEntity> _service;
    protected readonly IProblemDetailsMapper _problemDetailMapper;

    protected CrudControllerBase(
        IBaseService<TRequest, TResponse, TEntity> service,
        IProblemDetailsMapper problemDetailMapper)
    {
        _service = service;
        _problemDetailMapper = problemDetailMapper;
    }

    [HttpGet("{id}")]
    [MapToApiVersion("1")]
    [EndpointSummary($"Get element")]
    [EndpointDescription($"Get a element by id")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status404NotFound,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status500InternalServerError,
        Type = typeof(ProblemDetails))]
    public virtual async Task<ActionResult<TResponse>> GetAsync(
        [Description($"Id of element"), FromRoute] Guid id)
    {
        Result<TResponse> response =
            await _service.GetAsync(id);

        if (!response.IsSuccess)
        {
            return _problemDetailMapper.Map(response)!;
        }

        return response.Item!;
    }

    [HttpGet]
    [MapToApiVersion("1")]
    [EndpointSummary($"Get all elements")]
    [EndpointDescription($"Get all elements, filtering or not the result.")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status500InternalServerError,
        Type = typeof(ProblemDetails))]
    public virtual async Task<ActionResult<PaginatedResult<TResponse>>> GetAllAsync(
        [Description($"Filter in order to obtain specific element"),
        FromQuery] TFilters filters)
    {
        Result<PaginatedResult<TResponse>> response =
            await _service.GetAllAsync(filters);

        return response.Item!;
    }

    [HttpPost]
    [MapToApiVersion("1")]
    [EndpointSummary($"Create element")]
    [EndpointDescription($"Create an element")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status500InternalServerError,
        Type = typeof(ProblemDetails))]
    public virtual async Task<ActionResult<TResponse>> CreateAsync(
        [Description($"Body with the information to create an element. " +
        $"The id of the element it's going to be generated automatically so " +
        $"you don't have to specify any."),
        FromBody] TRequest request)
    {
        Result<TResponse> response = await _service.CreateAsync(request);

        return CreatedAtAction(
            actionName: null,
            response.Item!);
    }

    [HttpPut("{id}")]
    [MapToApiVersion("1")]
    [EndpointSummary($"Update element")]
    [EndpointDescription($"Update an element")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status404NotFound,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status500InternalServerError,
        Type = typeof(ProblemDetails))]
    public virtual async Task<ActionResult<TResponse>> UpdateAsync(
        [Description($"Id of element"), FromRoute] Guid id,
        [Description(
            $"Body with the information to update an element. " +
            $"It's important that Id specified in route matches with the Id in the body."),
        FromBody] TRequest request)
    {
        if (id != request.Id)
        {
            return Problem(
                title: "Problem with Ids specified",
                statusCode: StatusCodes.Status400BadRequest,
                detail: "The id specified is not the same in the payload.");
        }

        Result<TResponse> response = 
            await _service.UpdateAsync(id, request);

        if (!response.IsSuccess)
        {
            _problemDetailMapper.Map(response);
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [MapToApiVersion("1")]
    [EndpointSummary($"Delete element")]
    [EndpointDescription($"Delete an element")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status404NotFound,
        Type = typeof(ProblemDetails))]
    [ProducesResponseType(
        StatusCodes.Status500InternalServerError,
        Type = typeof(ProblemDetails))]
    public virtual async Task<ActionResult> DeleteAsync(
        [Description($"Id of element"), FromRoute] Guid id)
    {
        Result response = await _service.DeleteAsync(id);

        if (!response.IsSuccess)
        {
            return _problemDetailMapper.Map(response)!;
        }

        return NoContent();
    }
}
