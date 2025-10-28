using Asp.Versioning;
using Template.Application.Extensions;
using Template.Infrastructure.Extensions;
using Template.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddApiVersioning(option =>
{
    option.DefaultApiVersion = new ApiVersion(1, 0);
    option.ReportApiVersions = true;

    // You will have to specify the version via headers.
    option.ApiVersionReader = new HeaderApiVersionReader("X-Api-Version");
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
string[] versions = ["v1"];
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApiWithVersioning(versions);
builder.Services.AddPresentationDependencies();
builder.Services.AddApplicationDependencies();
builder.Services.AddInfrastructureDependencies(
    builder.Configuration.GetConnectionString("DefaultConnection"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Docker"))
{
    app.MapOpenApi();
    app.AddApiUIWithVersioning(versions);
    app.ApplyMigrations();
}

app.UseExceptionHandler("/error");
app.UseStatusCodePages();

if(!app.Environment.IsEnvironment("Docker"))
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
