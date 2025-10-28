using Microsoft.EntityFrameworkCore;
using Template.Domain.Models;
using Template.Infrastructure.Context;
using Template.Infrastructure.Repositories.Interfaces;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Infrastructure.Repositories.Implementations;

public abstract class BaseRepository<T> : IBaseRepository<T> where T : BaseModel
{
    protected AppDbContext Context { get; private set; }
    protected DbSet<T> DbSet { get; private set; }

    protected BaseRepository(AppDbContext context, DbSet<T> dbSet)
    {
        Context = context;
        DbSet = dbSet;
    }

    public virtual async Task<T> CreateAsync(
        T entity, CancellationToken token = default)
    {
        var entityEntry = await Context.AddAsync(entity, token);

        return entityEntry.Entity;
    }

    public virtual async Task<bool> DeleteAsync(
        Guid id, CancellationToken token = default)
    {
        var entity =
            await DbSet.FirstOrDefaultAsync(e => e.Id == id, token);

        if (entity is null)
        {
            return false;
        }

        Context.Remove(entity);

        return true;
    }

    public virtual async Task<T?> GetAsync(
        Guid id, CancellationToken token = default) =>
        await DbSet.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, token);

    public virtual async Task<PaginatedResult<T>> GetAllAsync(
        BaseFilters filters, CancellationToken token = default)
    {
        IQueryable<T> query = DbSet.AsNoTracking();

        query = ApplyPagination(query, filters.Page, filters.PageSize);
        query = ApplyFilters(query, filters);

        int totalCount = await query.CountAsync(token);
        List<T> result = await query.ToListAsync(token);

        return new PaginatedResult<T>(result, filters.Page, filters.PageSize, totalCount);
    }

    protected IQueryable<T> ApplyPagination(
        IQueryable<T> query, int page, int pageSize) =>
        query.Skip((page - 1) * pageSize).Take(pageSize);

    protected virtual IQueryable<T> ApplyFilters(
        IQueryable<T> query, BaseFilters filters)
    {
        if (filters.CreatedAt is not null)
        {
            query = query.Where(e => e.CreatedAt == filters.CreatedAt);
        }
        if (filters.UpdatedAt is not null)
        {
            query = query.Where(e => e.UpdatedAt == filters.UpdatedAt);
        }

        return query;
    }

    public virtual async Task<T?> UpdateAsync(
        Guid id, T entity, CancellationToken token = default)
    {
        if (!await DbSet.AsNoTracking().AnyAsync(e => e.Id == id, token))
        {
            return null;
        }

        Context.Update(entity);

        return entity;
    }
}
