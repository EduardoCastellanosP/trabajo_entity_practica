# ---------- Runtime base ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
# En .NET 8+ la imagen expone 8080 por defecto. Puedes mapearlo desde compose.

# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiamos primero los .csproj para aprovechar caché
COPY practica-c-sharp.Api/practica-c-sharp.Api.csproj practica-c-sharp.Api/
COPY practica-c-sharp.Application/practica-c-sharp.Application.csproj practica-c-sharp.Application/
COPY practica-c-sharp.Domain/practica-c-sharp.Domain.csproj practica-c-sharp.Domain/
COPY practica-c-sharp.Infrastructure/practica-c-sharp.Infrastructure.csproj practica-c-sharp.Infrastructure/

# Restauramos dependencias
RUN dotnet restore practica-c-sharp.Api/practica-c-sharp.Api.csproj

# Copiamos el resto del código fuente
COPY . .

# Compilamos y publicamos
WORKDIR /src/practica-c-sharp.Api
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# ---------- Final ----------
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "practica-c-sharp.Api.dll"]
