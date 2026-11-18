# 1. Angular build (Node major from .nvmrc)
FROM node:24-bookworm-slim AS web
WORKDIR /web
COPY src/Aries.Bookings.Web/package*.json ./
RUN npm ci
COPY src/Aries.Bookings.Web/ ./
RUN npm run build

# 2. .NET publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY global.json Aries.Bookings.sln Directory.*.props BannedSymbols.txt ./
COPY src/ src/
RUN dotnet publish src/Aries.Bookings.Api -c Release -o /app -p:PublishReadyToRun=true -r linux-x64 --self-contained false
COPY --from=web /web/dist/aries-bookings-web/browser /app/wwwroot

# 3. Runtime (tzdata from -extra: the rules convert to Europe/London in code)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra
WORKDIR /app
COPY --from=api /app ./
ENV ASPNETCORE_HTTP_PORTS=10000 \
    DOTNET_gcServer=0 \
    TZ=Etc/UTC
EXPOSE 10000
ENTRYPOINT ["dotnet", "Aries.Bookings.Api.dll"]
