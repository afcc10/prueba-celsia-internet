FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY src/CelsiaInternet.Api/CelsiaInternet.Api.csproj src/CelsiaInternet.Api/
RUN dotnet restore src/CelsiaInternet.Api/CelsiaInternet.Api.csproj

COPY src/CelsiaInternet.Api/ src/CelsiaInternet.Api/
RUN dotnet publish src/CelsiaInternet.Api/CelsiaInternet.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN useradd --uid 1000 appuser
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CelsiaInternet.Api.dll"]
