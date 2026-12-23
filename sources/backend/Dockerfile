# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY Directory.Build.props Directory.Packages.props ./
COPY Sources/ Sources/
RUN dotnet restore Sources/FinTrackr.Api/FinTrackr.Api.csproj
# The OpenAPI document is only used in the repository, to generate the API client of the webapp
RUN dotnet publish Sources/FinTrackr.Api/FinTrackr.Api.csproj -c Release -o out --no-restore -p:OpenApiGenerateDocumentsOnBuild=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/out .
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80
ENTRYPOINT ["dotnet", "FinTrackr.Api.dll"]
