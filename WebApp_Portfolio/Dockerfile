# =============================================================================
# WebApp_Portfolio Dockerfile
# Multi-stage build for ASP.NET Core 10.0 Razor Pages with Identity
# =============================================================================

# -----------------------------------------------------------------------------
# Stage 1: Build
# -----------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy csproj and restore dependencies (layer caching optimization)
COPY ["WebApp_Portfolio/WebApp_Portfolio.csproj", "WebApp_Portfolio/"]
RUN dotnet restore "WebApp_Portfolio/WebApp_Portfolio.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/WebApp_Portfolio"
RUN dotnet build "WebApp_Portfolio.csproj" -c Release -o /app/build --no-restore

# -----------------------------------------------------------------------------
# Stage 2: Publish
# -----------------------------------------------------------------------------
FROM build AS publish
RUN dotnet publish "WebApp_Portfolio.csproj" -c Release -o /app/publish \
    /p:UseAppHost=false

# -----------------------------------------------------------------------------
# Stage 3: Runtime (Production)
# -----------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final

WORKDIR /app

# Copy published app
COPY --from=publish /app/publish .

# Create logs directory with proper permissions for the built-in 'app' user
# .NET 8+ images include a non-root 'app' user (UID 1654)
RUN mkdir -p /app/logs && chown -R app:app /app

# Security: Run as non-root user (built-in 'app' user in .NET images)
USER app

# Expose port 8080 (non-privileged port for non-root user)
EXPOSE 8080

# Environment configuration
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Health check using wget (curl not available in slim images)
HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD wget --no-verbose --tries=1 --spider http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "WebApp_Portfolio.dll"]
