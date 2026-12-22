FROM node:22-alpine AS web-build
WORKDIR /web
COPY Pulcini.Web/package*.json ./
RUN npm ci
COPY Pulcini.Web/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src
COPY Pulcini.Api/Pulcini.Api.csproj Pulcini.Api/
RUN dotnet restore Pulcini.Api/Pulcini.Api.csproj
COPY Pulcini.Api/ Pulcini.Api/
RUN dotnet publish Pulcini.Api/Pulcini.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
COPY --from=api-build /app/publish .
COPY --from=web-build /web/dist ./wwwroot
ENTRYPOINT ["dotnet", "Pulcini.Api.dll"]
