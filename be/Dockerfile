FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY src/Devora.Api/Devora.Api.csproj src/Devora.Api/
COPY src/Devora.Data/Devora.Data.csproj src/Devora.Data/
COPY src/Devora.Repositories/Devora.Repositories.csproj src/Devora.Repositories/
COPY src/Devora.Services/Devora.Services.csproj src/Devora.Services/
RUN dotnet restore src/Devora.Api/Devora.Api.csproj

COPY src/ src/
RUN dotnet publish src/Devora.Api/Devora.Api.csproj --no-restore -c Release -o /publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && install -d -m 0700 -o app -g app /var/spool/devora/uploads

COPY --from=build /publish/ ./
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_TEMP=/var/spool/devora/uploads
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "Devora.Api.dll"]
