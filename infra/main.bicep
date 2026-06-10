@description('Azure region for all resources. Defaults to the resource group location.')
param location string = resourceGroup().location

@description('Base name used to derive resource names. Must be globally unique-ish for the web app and SQL server.')
param appName string = 'tickster-app'

@description('App Service plan SKU. F1 is the free tier — fine for a throwaway POC.')
param appServicePlanSku string = 'F1'

@description('SQL administrator login name.')
param sqlAdminLogin string = 'ticksteradmin'

@description('SQL administrator password. Hardcoded for this throwaway POC only.')
@secure()
param sqlAdminPassword string = 'Hejsan123'

@description('Name of the application database.')
param databaseName string = 'TicksterDb'

var planName = '${appName}-plan'
var sqlServerName = toLower('${appName}-sql')
var connectionString = 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Database=${databaseName};User ID=${sqlAdminLogin};Password=${sqlAdminPassword};Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'

// --- App Service plan (Linux) ---
resource appServicePlan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: planName
  location: location
  sku: {
    name: appServicePlanSku
  }
  kind: 'linux'
  properties: {
    reserved: true // required for Linux
  }
}

// --- Web App ---
resource webApp 'Microsoft.Web/sites@2023-12-01' = {
  name: appName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      alwaysOn: appServicePlanSku != 'F1' && appServicePlanSku != 'D1'
      connectionStrings: [
        {
          name: 'DefaultConnection'
          connectionString: connectionString
          type: 'SQLAzure'
        }
      ]
    }
  }
}

// --- Azure SQL ---
resource sqlServer 'Microsoft.Sql/servers@2023-08-01-preview' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: sqlAdminLogin
    administratorLoginPassword: sqlAdminPassword
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
  }
}

resource sqlDatabase 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sqlServer
  name: databaseName
  location: location
  sku: {
    name: 'Basic'
    tier: 'Basic'
  }
}

// Allow other Azure services (incl. the Web App) to reach the SQL server.
resource allowAzureServices 'Microsoft.Sql/servers/firewallRules@2023-08-01-preview' = {
  parent: sqlServer
  name: 'AllowAllAzureIPs'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

output webAppName string = webApp.name
output webAppUrl string = 'https://${webApp.properties.defaultHostName}'
output sqlServerFqdn string = sqlServer.properties.fullyQualifiedDomainName
