# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
# The extra variant includes ICU and time zone data for localized components.
FROM mcr.microsoft.com/dotnet/aspnet:11.0.1-azurelinux3.0-distroless-extra AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:11.0.101-azurelinux3.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/DemoWebSite/DemoWebSite.csproj", "src/DemoWebSite/"]
COPY ["src/SuperBlazorComponents/SuperBlazorComponents.csproj", "src/SuperBlazorComponents/"]
COPY ["src/SuperBlazorComponents.DataGridExporter/SuperBlazorComponents.DataGridExporter.csproj", "src/SuperBlazorComponents.DataGridExporter/"]
RUN dotnet restore "./src/DemoWebSite/DemoWebSite.csproj"
COPY . .
WORKDIR "/src/src/DemoWebSite"
RUN dotnet build "./DemoWebSite.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DemoWebSite.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DemoWebSite.dll"]
