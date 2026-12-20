# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Directory.Build.props", "."]
COPY ["src/Ceppec.Web.Api/Ceppec.Web.Api.csproj", "src/Ceppec.Web.Api/"]
COPY ["src/Ceppec.Infrastructure/Ceppec.Infrastructure.csproj", "src/Ceppec.Infrastructure/"]
COPY ["src/Ceppec.Application/Ceppec.Application.csproj", "src/Ceppec.Application/"]
COPY ["src/Ceppec.Domain/Ceppec.Domain.csproj", "src/Ceppec.Domain/"]
COPY ["src/Ceppec.SharedKernel/Ceppec.SharedKernel.csproj", "src/Ceppec.SharedKernel/"]
RUN dotnet restore "./src/Ceppec.Web.Api/Ceppec.Web.Api.csproj"
COPY . .
WORKDIR "/src/src/Ceppec.Web.Api"
RUN dotnet build "./Ceppec.Web.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Ceppec.Web.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ceppec.Web.Api.dll"]
