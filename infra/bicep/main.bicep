param envName string = 'dev'
param location string = resourceGroup().location
@secure()
param sqlAdminPassword string
param sqlAdminLogin string = 'sqladmin'

var namePrefix = 'besok-${envName}'

module storage 'modules/storage.bicep' = {
  name: 'storage'
  params: {
    namePrefix: namePrefix
    location: location
  }
}

module insights 'modules/appinsights.bicep' = {
  name: 'appinsights'
  params: {
    namePrefix: namePrefix
    location: location
  }
}

module sql 'modules/sql.bicep' = {
  name: 'sql'
  params: {
    namePrefix: namePrefix
    location: location
    adminLogin: sqlAdminLogin
    adminPassword: sqlAdminPassword
  }
}

module func 'modules/functionapp.bicep' = {
  name: 'functionapp'
  params: {
    namePrefix: namePrefix
    location: location
    storageAccountName: storage.outputs.storageAccountName
    appInsightsConnectionString: insights.outputs.appInsightsConnectionString
  }
}

output functionAppName string = func.outputs.functionAppName
output sqlServerName string = sql.outputs.sqlServerName
output sqlDatabaseName string = sql.outputs.sqlDatabaseName
