# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file first for better Docker layer caching
COPY StudentPortal.csproj .

# Restore NuGet packages
RUN dotnet restore

# Copy the rest of the project
COPY . .

# Publish the application
RUN dotnet publish -c Release -o /app/publish --no-restore


# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Application listens on port 8080 inside the container
ENV ASPNETCORE_URLS=http://+:8080

# Copy published application
COPY --from=build /app/publish .

# Document the container port
EXPOSE 8080

# Start the ASP.NET Core application
ENTRYPOINT ["dotnet", "StudentPortal.dll"]