---
name: azure-deploy
description: "Azure deployment workflow for Tickster. Use when deploying to Azure App Service, configuring Azure SQL, setting up CI/CD, or troubleshooting production issues."
---

# Azure Deployment

## When to Use

- Deploying Tickster to Azure for the first time
- Updating the production deployment
- Configuring Azure SQL Database connection
- Setting up or debugging CI/CD pipeline
- Troubleshooting production issues

## Prerequisites

- Azure CLI installed (`az --version`)
- Azure subscription with appropriate permissions
- Docker installed (for building the container image)
- Dockerfile in `src/Tickster.Web/`

## Procedure

### 1. Build the Docker Image

```bash
docker build -t tickster-web -f src/Tickster.Web/Dockerfile .
```

### 2. Create Azure Resources (First Time Only)

```bash
# Login
az login

# Create resource group
az group create --name tickster-rg --location swedencentral

# Create Azure SQL Server and database
az sql server create --name tickster-sql --resource-group tickster-rg \
  --admin-user ticksteradmin --admin-password '<StrongPassword>'
az sql db create --name tickster-db --resource-group tickster-rg \
  --server tickster-sql --service-objective Basic

# Allow Azure services to access the SQL server
az sql server firewall-rule create --name AllowAzure --resource-group tickster-rg \
  --server tickster-sql --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0

# Create App Service plan and web app
az appservice plan create --name tickster-plan --resource-group tickster-rg \
  --sku B1 --is-linux
az webapp create --name tickster-app --resource-group tickster-rg \
  --plan tickster-plan --runtime "DOTNETCORE:8.0"
```

### 3. Configure Connection String

```bash
az webapp config connection-string set --name tickster-app \
  --resource-group tickster-rg --connection-string-type SQLAzure \
  --settings DefaultConnection="Server=tcp:tickster-sql.database.windows.net,1433;Database=tickster-db;User ID=ticksteradmin;Password=<StrongPassword>;Encrypt=True;TrustServerCertificate=False;"
```

### 4. Deploy

```bash
# Using ZIP deploy (simplest)
dotnet publish src/Tickster.Web -c Release -o ./publish
cd publish && zip -r ../deploy.zip . && cd ..
az webapp deploy --name tickster-app --resource-group tickster-rg \
  --src-path deploy.zip --type zip
```

### 5. Apply Migrations to Azure SQL

```bash
# Set the Azure connection string temporarily and run migrations
dotnet ef database update --project src/Tickster.Web \
  --connection "Server=tcp:tickster-sql.database.windows.net,1433;Database=tickster-db;User ID=ticksteradmin;Password=<StrongPassword>;Encrypt=True;"
```

### 6. Verify

- Navigate to `https://tickster-app.azurewebsites.net`
- Confirm: registration, login, ticket creation, admin panel all function correctly
- Check Application Logs: `az webapp log tail --name tickster-app --resource-group tickster-rg`

## Environment Configuration

| Setting | Local (Docker) | Azure |
|---------|---------------|-------|
| SQL Server | `localhost,1433` via Docker Compose | `tickster-sql.database.windows.net,1433` |
| Connection string | `appsettings.Development.json` | Azure App Service → Configuration → Connection Strings |
| HTTPS | Optional | Required (enable HTTPS Only in App Service) |

## Troubleshooting

| Problem | Solution |
|---------|----------|
| "Cannot connect to Azure SQL" | Check firewall rules; ensure "Allow Azure services" is enabled |
| 500 errors after deploy | Check `az webapp log tail`; likely a missing connection string or failed migration |
| Migrations fail against Azure SQL | Verify connection string; ensure your IP is in the SQL firewall rules for local `ef database update` |
| App starts but Identity pages 404 | Ensure Identity UI package is included in the published output |
