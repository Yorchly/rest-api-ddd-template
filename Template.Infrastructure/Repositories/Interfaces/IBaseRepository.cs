using Template.Domain.Models;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Infrastructure.Repositories.Interfaces;

public interface IBaseRepository<T> where T : BaseModel
{
    public Task<T> CreateAsync(
        T entity, CancellationToken token = default);

    public Task<bool> DeleteAsync(
        Guid id, CancellationToken token = default);

    public Task<T?> GetAsync(
        Guid id, CancellationToken token = default);

    public Task<PaginatedResult<T>> GetAllAsync(
        BaseFilters filters, 
        CancellationToken token = default);

    public Task<T?> UpdateAsync(
        Guid id, T entity, CancellationToken token = default);
}
