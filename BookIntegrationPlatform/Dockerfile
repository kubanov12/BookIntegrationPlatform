FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BookIntegrationPlatform/BookIntegrationPlatform.csproj", "BookIntegrationPlatform/"]

RUN dotnet restore "BookIntegrationPlatform/BookIntegrationPlatform.csproj"

COPY . .

WORKDIR "/src/BookIntegrationPlatform"

RUN dotnet publish "BookIntegrationPlatform.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:80

EXPOSE 80

ENTRYPOINT ["dotnet", "BookIntegrationPlatform.dll"]