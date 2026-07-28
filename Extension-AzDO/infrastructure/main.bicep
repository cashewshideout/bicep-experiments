targetScope = 'local'
extension azdoworkitem

param organization string
param project string
param operationsList array

resource azdoworkitemResource 'AzDOWorkItem' = {
  organization: organization
  project: project
  workItemType: 'ProductBacklogItem'
  operations: operationsList
}
