# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["WebApp_Portfolio/WebApp_Portfolio.csproj", "WebApp_Portfolio/"]
RUN dotnet restore "WebApp_Portfolio/WebApp_Portfolio.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/WebApp_Portfolio"
RUN dotnet build "WebApp_Portfolio.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "WebApp_Portfolio.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Copy published app
COPY --from=publish /app/publish .

# Set environment
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "WebApp_Portfolio.dll"]
