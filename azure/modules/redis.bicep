@description('Redis Cache name')
param cacheName string

@description('Location')
param location string = resourceGroup().location

resource redisCache 'Microsoft.Cache/redis@2023-08-01' = {
  name: cacheName
  location: location
  properties: {
    sku: {
      name: 'Basic'
      family: 'C'
      capacity: 0
    }
    enableNonSslPort: false
    minimumTlsVersion: '1.2'
  }
}

output hostName string = redisCache.properties.hostName
output connectionString string = '${redisCache.properties.hostName}:6380,ssl=true,password=${redisCache.listKeys().primaryKey}'
