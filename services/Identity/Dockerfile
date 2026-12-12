
# Stage 1: Build the Identity Service.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files to restore dependencies.
COPY src/FlowERP.Identity.Domain/*.csproj src/FlowERP.Identity.Domain/
COPY src/FlowERP.Identity.Application/*.csproj src/FlowERP.Identity.Application/
COPY src/FlowERP.Identity.Infrastructure/*.csproj src/FlowERP.Identity.Infrastructure/
COPY src/FlowERP.Identity.Api/*.csproj src/FlowERP.Identity.Api/

# Restore NuGet packages.
RUN dotnet restore src/FlowERP.Identity.Api/FlowERP.Identity.Api.csproj

# Copy the application source code.
COPY src/ src/

# Publish the application in Release mode.
RUN dotnet publish src/FlowERP.Identity.Api/FlowERP.Identity.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Create the runtime image.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Configure the HTTP listening port.
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

# Copy only the published application.
COPY --from=build /app/publish .

# Run the Identity API.
ENTRYPOINT ["dotnet", "FlowERP.Identity.Api.dll"]
