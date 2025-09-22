param namePrefix string
param location string

resource ai 'Microsoft.Insights/components@2020-02-02' = {
  name: 'appi-${namePrefix}'
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    IngestionMode: 'ApplicationInsights'
  }
}

output appInsightsConnectionString string = ai.properties.ConnectionString
