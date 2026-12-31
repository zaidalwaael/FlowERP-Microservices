
# ==========================================
# Stage 1: Build Catalog Service
# ==========================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files
COPY src/FlowERP.Catalog.Domain/*.csproj src/FlowERP.Catalog.Domain/
COPY src/FlowERP.Catalog.Application/*.csproj src/FlowERP.Catalog.Application/
COPY src/FlowERP.Catalog.Infrastructure/*.csproj src/FlowERP.Catalog.Infrastructure/
COPY src/FlowERP.Catalog.Api/*.csproj src/FlowERP.Catalog.Api/

# Restore dependencies
RUN dotnet restore src/FlowERP.Catalog.Api/FlowERP.Catalog.Api.csproj

# Copy source code
COPY src/ src/

# Publish Catalog API
RUN dotnet publish src/FlowERP.Catalog.Api/FlowERP.Catalog.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ==========================================
# Stage 2: Runtime
# ==========================================

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "FlowERP.Catalog.Api.dll"]
