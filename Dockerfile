# ---------- Fase 1: compilar y publicar ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo los archivos que definen paquetes y referencias.
# Mientras no cambien, Docker reutiliza la capa del restore y no vuelve a descargar nada.
COPY Directory.Build.props Directory.Packages.props ./
COPY src/EnterpriseHub.Domain/EnterpriseHub.Domain.csproj src/EnterpriseHub.Domain/
COPY src/EnterpriseHub.Application/EnterpriseHub.Application.csproj src/EnterpriseHub.Application/
COPY src/EnterpriseHub.Infrastructure/EnterpriseHub.Infrastructure.csproj src/EnterpriseHub.Infrastructure/
COPY src/EnterpriseHub.Api/EnterpriseHub.Api.csproj src/EnterpriseHub.Api/
RUN dotnet restore src/EnterpriseHub.Api/EnterpriseHub.Api.csproj

# Después el código fuente, y publicar sin volver a restaurar.
COPY src/ src/
RUN dotnet publish src/EnterpriseHub.Api/EnterpriseHub.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- Fase 2: imagen final (solo el runtime) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Usuario sin privilegios (existe en las imágenes de .NET 8 en adelante)
USER app

ENTRYPOINT ["dotnet", "EnterpriseHub.Api.dll"]