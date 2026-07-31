using 'main.bicep'

param operationsList = [
    {
      operation: 'Add'
      path: '/fields/System.Title'
      value: 'New Work Item 12'
    }
    {
      operation: 'Add'
      path: '/fields/System.Description'
      value: 'Work item created using Bicep Local Extension'
    }
  ]

param organization = 'CashewsHideout'
param project =  'CashewsHideout'
