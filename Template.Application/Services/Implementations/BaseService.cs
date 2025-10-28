using Template.Application.DTOs;
using Template.Application.Mapper.Interfaces;
using Template.Application.Services.Interfaces;
using Template.Domain.Models;
using Template.Infrastructure.Repositories.Interfaces;
using Template.Infrastructure.UoW.Interfaces;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Application.Services.Implementations;

public abstract class BaseService<TRequest, TResponse, TEntity> :
    IBaseService<TRequest, TResponse, TEntity>
    where TRequest : BaseRequest
    where TResponse : BaseResponse
    where TEntity : BaseModel
{
    protected IUnitOfWork _unitOfWork;
    protected IObjectMapper _mapper;
    protected IBaseRepository<TEntity> _repository;

    private string _notFoundItem = "Item with id '{0}' could not be found.";

    public BaseService(IUnitOfWork unitOfWork, IObjectMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _repository = unitOfWork.GetRepository<TEntity>();
    }

    public async Task<Result<TResponse>> CreateAsync(
        TRequest requestEntity, CancellationToken token = default)
    {
        var entity = _mapper.Map<TRequest, TEntity>(requestEntity);

        TEntity result = await _repository.CreateAsync(entity, token);
        await _unitOfWork.SaveChangesAsync(token);

        return Result<TResponse>
            .Success(_mapper.Map<TEntity, TResponse>(result));
    }

    public virtual async Task<Result> DeleteAsync(
        Guid id, CancellationToken token = default)
    {
        bool isDeleted = await _repository.DeleteAsync(id, token);

        if (!isDeleted)
        {
            return Result.Failure(
                string.Format(_notFoundItem, id),
                statusCode: StatusCode.NOT_FOUND);
        }
        
        await _unitOfWork.SaveChangesAsync(token);

        return Result.Success();
    }

    public virtual async Task<Result<TResponse>> GetAsync(
        Guid id, CancellationToken token = default)
    {
        TEntity? entity = await _repository.GetAsync(id, token);

        if (entity is null)
        {
            return Result<TResponse>
                .Failure(
                    null, 
                    string.Format(_notFoundItem, id),
                    StatusCode.NOT_FOUND);
        }

        return Result<TResponse>.Success(_mapper.Map<TEntity, TResponse>(entity));
    }

    public virtual async Task<Result<PaginatedResult<TResponse>>> GetAllAsync(
        BaseFilters filters, CancellationToken token = default)
    {
        PaginatedResult<TEntity> result = 
            await _repository.GetAllAsync(filters, token);

        return Result<PaginatedResult<TResponse>>
            .Success(
                _mapper.Map<
                    PaginatedResult<TEntity>, 
                    PaginatedResult<TResponse>>(result));
    }

    public virtual async Task<Result<TResponse>> UpdateAsync(
        Guid id, TRequest requestEntity, CancellationToken token = default)
    {
        var entity = _mapper.Map<TRequest, TEntity>(requestEntity);

        TEntity? result = await _repository.UpdateAsync(id, entity, token);

        if (result is null)
        {
            return Result<TResponse>
                .Failure(
                    null, 
                    string.Format(_notFoundItem, id),
                    StatusCode.NOT_FOUND);
        }

        await _unitOfWork.SaveChangesAsync(token);

        return Result<TResponse>.Success(_mapper.Map<TEntity, TResponse>(result));
    }
}
