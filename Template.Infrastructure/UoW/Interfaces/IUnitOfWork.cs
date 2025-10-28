using Template.Domain.Models;
using Template.Infrastructure.Repositories.Interfaces;

namespace Template.Infrastructure.UoW.Interfaces;

public interface IUnitOfWork
{
    public IWeatherForecastRepository WeatherForecastRepository { get; }

    /// <summary>
    /// Generic method to obtain the repository.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    public IBaseRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseModel;

    /// <summary>
    /// Save changes made in the context.
    /// </summary>
    /// <param name="token"></param>
    /// <returns>Number of changes that have been saved.</returns>
    public Task<int> SaveChangesAsync(CancellationToken token = default);
}
