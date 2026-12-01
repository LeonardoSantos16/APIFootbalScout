# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
# aspnet 10.0.11 fixado por digest (manifest list: amd64, arm64, arm/v7)
FROM mcr.microsoft.com/dotnet/aspnet:11.0.0@sha256:ca396ece3f2a2e62c7a03f1d7d710b8bc7e8c9dea5597d091178d9f5bfca13f0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
# sdk 10.0.400 (runtime 10.0.11) fixado por digest
FROM mcr.microsoft.com/dotnet/sdk:11.0.100@sha256:2794448a07118a6eaf00f29ab5d2bf44928517ce5ff86505a63a69230374f599 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["global.json", "Directory.Build.props", "./"]
COPY ["APIFootballScout/APIFootballScout.csproj", "APIFootballScout/packages.lock.json", "APIFootballScout/"]
COPY ["APIFootballScout.ServiceDefaults/APIFootballScout.ServiceDefaults.csproj", "APIFootballScout.ServiceDefaults/packages.lock.json", "APIFootballScout.ServiceDefaults/"]
RUN dotnet restore "./APIFootballScout/APIFootballScout.csproj" --locked-mode
COPY . .
WORKDIR "/src/APIFootballScout"
RUN dotnet build "./APIFootballScout.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./APIFootballScout.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "APIFootballScout.dll"]