# Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution files
COPY ["MonApp.Api/MonApp.Api.csproj", "MonApp.Api/"]
COPY ["MonApp.Core/MonApp.Core.csproj", "MonApp.Core/"]
COPY ["MonApp.Data/MonApp.Data.csproj", "MonApp.Data/"]

# Restore dependencies
RUN dotnet restore "MonApp.Api/MonApp.Api.csproj"

# Copy everything else
COPY . .

# Build & publish
WORKDIR "/src/MonApp.Api"
RUN dotnet publish -c Release -o /app/publish

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MonApp.Api.dll"]