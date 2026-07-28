using 'main.bicep'

param operationsList = [
    {
      operation: 'Add'
      path: '/fields/System.Title'
      value: 'New Work Item 1'
    }
    {
      operation: 'Add'
      path: '/fields/System.Description'
      value: 'Work item created using Bicep Local Extension'
    }
  ]

param organization = ''
param project =  ''
