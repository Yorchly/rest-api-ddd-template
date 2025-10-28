using Template.Domain.Models;
using Template.Infrastructure.Context;
using Template.Infrastructure.Exceptions;
using Template.Infrastructure.Repositories.Interfaces;
using Template.Infrastructure.UoW.Interfaces;

namespace Template.Infrastructure.UoW.Implementations;

/// <summary>
/// Always use Unit of work in order to make changes in the entities.
/// You have to call SaveChangeAsync always in order to save all the 
/// changes made.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    public IWeatherForecastRepository WeatherForecastRepository { get; private set; }

    private readonly Dictionary<Type, object> _repositories = new();
    private readonly AppDbContext _appDbContext;

    public UnitOfWork(
        AppDbContext context,
        IWeatherForecastRepository weatherForecastRepository)
    {
        _appDbContext = context;

        WeatherForecastRepository = weatherForecastRepository;
        _repositories.Add(typeof(WeatherForecast), weatherForecastRepository);
    }

    public IBaseRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseModel
    {
        if (_repositories.TryGetValue(typeof(TEntity), out object? repository) && 
            repository is not null)
        {
            return (IBaseRepository<TEntity>)repository;
        }

        throw new InfrastructureException(
            "Repository specified does not exists.");
    }

    public async Task<int> SaveChangesAsync(CancellationToken token = default) =>
        await _appDbContext.SaveChangesAsync(token);
}
