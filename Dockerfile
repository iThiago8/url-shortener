FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY UrlShortener/src/ ./UrlShortener/src/
RUN dotnet publish UrlShortener/src/UrlShortener.API/UrlShortener.API.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080 \
    Serilog__WriteTo__1__Args__path=/tmp/urlshortener/log-.txt
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "UrlShortener.API.dll"]
