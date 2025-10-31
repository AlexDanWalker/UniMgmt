# Etapa base: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

# Etapa build: SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar solución y proyectos desde el contexto raíz (ya es el root del repo)
COPY UniMgmt.sln ./
COPY src/ ./src/

# Restaurar dependencias
RUN dotnet restore "src/UniMgmt.Api/UniMgmt.Api.csproj"

# Compilar la API
WORKDIR "/src/src/UniMgmt.Api"
RUN dotnet build "UniMgmt.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publicar
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "UniMgmt.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Etapa final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Variables de entorno
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Development

ENTRYPOINT ["dotnet", "UniMgmt.Api.dll"]
