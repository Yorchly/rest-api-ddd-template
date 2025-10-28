using Template.Application.DTOs;
using Template.Domain.Models;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Application.Services.Interfaces;

public interface IBaseService<TRequest, TResponse, TEntity> 
    where TRequest : BaseRequest
    where TResponse : BaseResponse
    where TEntity : BaseModel 
{
    public Task<Result<TResponse>> CreateAsync(
        TRequest requestEntity, CancellationToken token = default);

    public Task<Result> DeleteAsync(
        Guid id, CancellationToken token = default);

    public Task<Result<TResponse>> GetAsync(
        Guid id, CancellationToken token = default);

    public Task<Result<PaginatedResult<TResponse>>> GetAllAsync(
        BaseFilters filters, CancellationToken token = default);

    public Task<Result<TResponse>> UpdateAsync(
        Guid id, TRequest requestEntity, CancellationToken token = default);
}
