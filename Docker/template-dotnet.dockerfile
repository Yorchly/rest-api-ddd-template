# First step: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copying solution files and projects

COPY ../*.sln .
COPY ../Template.Application/Template.Application.csproj Template.Application/
COPY ../Template.Domain/Template.Domain.csproj Template.Domain/
COPY ../Template.Infrastructure/Template.Infrastructure.csproj Template.Infrastructure/
COPY ../Template.Presentation/Template.Presentation.csproj Template.Presentation/
COPY ../Template.Shared/Template.Shared.csproj Template.Shared/
COPY ../Template.UnitTests/Template.Application.UnitTests.csproj Template.UnitTests/

# Restoring dependencies

RUN dotnet restore

# Copying the rest of the files and building

COPY ../ ./
WORKDIR /src/Template.Presentation
RUN dotnet publish Template.Presentation.csproj -c Release -o /app/publish /p:UseAppHost=false

# Second step: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Exposing web port
EXPOSE 8080

# Entry point
ENTRYPOINT ["dotnet", "Template.Presentation.dll"]