# FlowERP - Docker Local Development

## Requirements
- Docker Desktop with Linux containers
- SQL Server accessible from Docker over TCP/IP
- Two databases: FlowERP_Identity and FlowERP_Catalog
- SQL Server logins with permissions scoped to their respective databases

## Environment Configuration
1. Create a FlowERP-Docker folder under your Windows user profile.
2. Copy the files from docker/examples into that folder.
3. Rename the files to identity.env, catalog.env, and gateway.env.
4. Replace all placeholder passwords and JWT signing keys.
5. Use the same JWT issuer, audience, and signing key across the services.
6. Use host.docker.internal,1433 to connect to SQL Server running on Windows.
7. Apply the required EF Core migrations using an authorized development account before starting the services.

## Docker Network
Create the external Docker network if it does not already exist:
docker network create flowerp-network

## Start Services
Run from the repository root:
docker compose up -d --build

## Check Services
docker compose ps

## Local Endpoints
- Identity: http://localhost:8080
- Gateway: http://localhost:8081
- Catalog: http://localhost:8082
- Gateway health: http://localhost:8081/health

## Stop Services
docker compose stop

## Security Notes
- Never commit actual environment files, passwords, or JWT secrets.
- Example environment files contain placeholders only.
- Database credentials must be created independently for each developer.
- SQL Server is hosted outside Docker in this development setup.
- TrustServerCertificate=True is for local development only.
- This Compose configuration currently targets Windows development environments.
