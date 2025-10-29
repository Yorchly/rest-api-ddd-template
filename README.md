# rest-api-ddd-template
Template for a .NET 9 project using a DDD (Driven Domain Design) adaptation

# Migrations
## Pre-requisites
You have to install EF Core Tools. For this, you have to open Visual Studio and go to `Tools > NuGet Package Manager > Package Manager Console`. Once you have a console opened, you have to write the following command: `dotnet tool install --global dotnet-ef`

## Add new migration
In the same *Package Manager Console* you have to write the following command:

`dotnet ef migrations add Initial --project .\Template.Infrastructure --startup-project .\Template.Presentation`

## Applying migrations
The project is configured in "Development" & "Docker" environments to automatically apply pending migrations so you don't need to apply it by yourself.
