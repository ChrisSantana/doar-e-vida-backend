# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY DonatingIsLife.sln ./
COPY src/DonatingIsLife.Domain/DonatingIsLife.Domain.csproj src/DonatingIsLife.Domain/
COPY src/DonatingIsLife.Application/DonatingIsLife.Application.csproj src/DonatingIsLife.Application/
COPY src/DonatingIsLife.Data/DonatingIsLife.Data.csproj src/DonatingIsLife.Data/
COPY src/DonatingIsLife.Identity/DonatingIsLife.Identity.csproj src/DonatingIsLife.Identity/
COPY src/DonatingIsLife.Api/DonatingIsLife.Api.csproj src/DonatingIsLife.Api/

# Restore dependencies
RUN dotnet restore

# Copy all source files
COPY src/ src/

# Build and publish
WORKDIR /src/src/DonatingIsLife.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Create non-root user
RUN addgroup --system --gid 1000 dotnetuser && \
    adduser --system --uid 1000 --ingroup dotnetuser dotnetuser

# Copy published app
COPY --from=build /app/publish .

# Set ownership
RUN chown -R dotnetuser:dotnetuser /app

# Switch to non-root user
USER dotnetuser

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=60s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "DonatingIsLife.Api.dll"]
