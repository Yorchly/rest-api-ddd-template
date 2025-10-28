using Microsoft.EntityFrameworkCore;
using Template.Domain.Models;

namespace Template.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<WeatherForecast> WeatherForecasts { get; set; }

    /// <summary>
    /// Apply pending migrations when the app runs. Also it
    /// will create the database if it does not exists.
    /// </summary>
    public void ApplyMigrations() =>
        Database.Migrate();
}
