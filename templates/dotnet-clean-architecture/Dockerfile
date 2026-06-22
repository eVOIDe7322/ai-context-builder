FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY Directory.Build.props Directory.Packages.props global.json ./
COPY src/CleanArchitectureTemplate.Domain/*.csproj src/CleanArchitectureTemplate.Domain/
COPY src/CleanArchitectureTemplate.Shared/*.csproj src/CleanArchitectureTemplate.Shared/
COPY src/CleanArchitectureTemplate.Application/*.csproj src/CleanArchitectureTemplate.Application/
COPY src/CleanArchitectureTemplate.Infrastructure/*.csproj src/CleanArchitectureTemplate.Infrastructure/
COPY src/CleanArchitectureTemplate.Api/*.csproj src/CleanArchitectureTemplate.Api/

RUN dotnet restore src/CleanArchitectureTemplate.Api/CleanArchitectureTemplate.Api.csproj

COPY . .
RUN dotnet publish src/CleanArchitectureTemplate.Api/CleanArchitectureTemplate.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "CleanArchitectureTemplate.Api.dll"]
