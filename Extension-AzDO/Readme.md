
# Bicep Local Extension

## Overview
Simple Bicep Extension to create Azure DevOps Work Items.
[Blog Post](https://pocketdeveloper.me/post/ilearnedsomething/07-30-2026-bicep-local-extensions/)

## Extension Source

`src/Program.cs`

`src/AzDOWorkItem.Extension.csproj`

`src/Handlers/AzDOWorkItemHandler.cs`

`src/Models/Models.cs`

## Pre-requisites

[Bicep CLI](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/install#azure-powershell)

- Local deploy commands are not available in the Azure CLI bicep commands at the time of this repo creation.

[.NET 9.0+](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

- My example uses .NET 10.0


## Publish Extension Locally

```
cd Extension-AzDO/src

dotnet publish --configuration release -r osx-arm64 .
dotnet publish --configuration release -r linux-x64 .
dotnet publish --configuration release -r win-x64 .

bicep publish-extension --bin-osx-arm64 ./bin/release/net10.0/osx-arm64/publish/bicep-ext-azdoworkitem --bin-linux-x64 ./bin/release/net10.0/linux-x64/publish/bicep-ext-azdoworkitem --bin-win-x64 ./bin/release/net10.0/win-x64/publish/bicep-ext-azdoworkitem.exe --target ./bin/bicep-ext-azdoworkitem --force

```

## Use the extension

`infrastructure/bicepconfig.json`

`infrastructure/main.bicep`

`infrastructure/parameters/main.bicepparam`

There are a couple ways to authenticate to AzDO in the terminal for 

Use Azure DevOps CLI Extension
```
az login
az devops configure --defaults organization=https://dev.azure.com/YourOrg project=YourProject
az devops login --organization https://dev.azure.com/YourOrg
//Enter PAT (Work Item - Read & Write)
```

Get Access token using Azure CLI
```
# Login to Azure
az login
az account get-access-token --resource https://app.vssps.visualstudio.com
```

### Deploy
```
bicep local-deploy parameters/main.bicepparam

```

## Resources

[Blog Post](https://pocketdeveloper.me/post/ilearnedsomething/07-30-2026-bicep-local-extensions/)

[Microsoft Quickstart Guide](https://github.com/Azure/bicep/blob/main/docs/experimental/local-deploy-dotnet-quickstart.md)