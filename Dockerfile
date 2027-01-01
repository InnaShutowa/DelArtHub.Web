# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Сначала копируем проекты и solution для восстановления зависимостей
COPY DelArtHub.Web/DelArtHub.Web.sln DelArtHub.Web/
COPY DelArtHub.Web/DelArtHub.Web.csproj DelArtHub.Web/
COPY DelArtHub.Common/DelArtHub.Common.csproj DelArtHub.Common/
COPY DelArtHub.Services/DelArtHub.Services.csproj DelArtHub.Services/
COPY DelArtHub.Data/DelArtHub.Data.csproj DelArtHub.Data/

RUN dotnet restore DelArtHub.Web/DelArtHub.Web.sln

# Копируем исходники
COPY . .

# Публикуем API
RUN dotnet publish DelArtHub.Web/DelArtHub.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Этап запуска
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:5001
EXPOSE 5001

ENTRYPOINT ["dotnet", "DelArtHub.Web.dll"]
