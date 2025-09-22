param namePrefix string
param location string
param adminLogin string
@secure() param adminPassword string

resource sqlServer 'Microsoft.Sql/servers@2022-05-01-preview' = {
  name: 'sql-${namePrefix}'
  location: location
  properties: {
    administratorLogin: adminLogin
    administratorLoginPassword: adminPassword
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
  }
}

resource firewall 'Microsoft.Sql/servers/firewallRules@2022-05-01-preview' = {
  name: 'AllowAllWindowsAzureIps'
  parent: sqlServer
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

resource db 'Microsoft.Sql/servers/databases@2022-05-01-preview' = {
  name: 'db-${namePrefix}'
  parent: sqlServer
  sku: {
    name: 'Basic'
    tier: 'Basic'
  }
  properties: {
    zoneRedundant: false
  }
}

output sqlServerName string = sqlServer.name
output sqlDatabaseName string = db.name
