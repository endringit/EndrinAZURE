param namePrefix string
param location string

resource sa 'Microsoft.Storage/storageAccounts@2023-04-01' = {
  name: uniqueString(namePrefix, resourceGroup().id)
  location: location
  sku: {
    name: 'Standard_LRS'
  }
  kind: 'StorageV2'
  properties: {
    minimumTlsVersion: 'TLS1_2'
    allowBlobPublicAccess: false
  }
}

output storageAccountName string = sa.name
