
# Bicep Local Extension

## Overview
Simple Bicep Extension to create Azure DevOps Work Items.

## Extension Source

`src/Program.cs`

`src/AzDOWorkItem.Extension.csproj`

`src/Handlers/AzDOWorkItemHandler.cs`

`src/Models/Models.cs`



## Publish Extension Locally

```

cd Extension-AzDO/src

dotnet publish --configuration release -r osx-arm64 .
dotnet publish --configuration release -r linux-x64 .
dotnet publish --configuration release -r win-x64 .

bicep publish-extension --bin-osx-arm64 ./bin/net10.0/release/osx-arm64/publish/bicep-ext-azdoworkitem --bin-linux-x64 ./bin/release/linux-x64/publish/bicep-ext-azdoworkitem --bin-win-x64 ./bin/release/win-x64/publish/bicep-ext-azdoworkitem.exe --target ./bin/bicep-ext-azdoworkitem --force

```

## Use the extension

`infrastructure/bicepconfig.json`

`infrastructure/main.bicep`

`infrastructure/parameters/main.bicepparam`

```

cd Extension-AzDO/infrastructure

# Install AzDO CLI Extension (One-time)
az extension add --name azure-devops

# Login to Azure
az login

#

bicep local-deploy parameters/main.bicepparam

```

## Resources

[Blog Post]()

[Microsoft Quickstart Guide](https://github.com/Azure/bicep/blob/main/docs/experimental/local-deploy-dotnet-quickstart.md)