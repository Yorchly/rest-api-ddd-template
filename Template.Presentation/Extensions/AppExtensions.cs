using Scalar.AspNetCore;
using Template.Infrastructure.Context;

namespace Template.Presentation.Extensions;

public static class AppExtensions
{
    public static void AddApiUIWithVersioning(
        this WebApplication app, IEnumerable<string> versions) =>
        app.MapScalarApiReference(options =>
            options.AddDocuments(versions));

    /// <summary>
    /// Automatically apply pending migrations when the app runs. Also it
    /// will create the database if it does not exists.
    /// </summary>
    /// <param name="app"></param>
    public static void ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        database.ApplyMigrations();
    }
}
