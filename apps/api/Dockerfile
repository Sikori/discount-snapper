# Build context: apps/api
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY SchnappRabatt.Api/SchnappRabatt.Api.csproj SchnappRabatt.Api/
RUN dotnet restore SchnappRabatt.Api
COPY SchnappRabatt.Api/ SchnappRabatt.Api/
RUN dotnet publish SchnappRabatt.Api -c Release -o /app --no-restore
# Migrations ship as a standalone executable, run by Coolify's pre-deployment command (see README).
RUN dotnet tool install --tool-path /tools dotnet-ef --version 10.0.15 \
 && /tools/dotnet-ef migrations bundle --project SchnappRabatt.Api -o /app/efbundle

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "SchnappRabatt.Api.dll"]
