FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./

COPY src/Notes.Domain/Notes.Domain.csproj src/Notes.Domain/
COPY src/Notes.Application/Notes.Application.csproj src/Notes.Application/
COPY src/Notes.Infrastructure/Notes.Infrastructure.csproj src/Notes.Infrastructure/
COPY src/Notes.Api/Notes.Api.csproj src/Notes.Api/

RUN dotnet restore src/Notes.Api/Notes.Api.csproj

COPY src/ src/

RUN dotnet publish src/Notes.Api/Notes.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Notes.Api.dll"]