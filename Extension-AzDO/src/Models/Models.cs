using System.Text.Json.Serialization;
using Azure.Bicep.Types.Concrete;
using Bicep.Local.Extension.Types.Attributes;
using System.Collections.Generic;

public enum WorkItemType
{
    Story,
    Bug,
    ProductBacklogItem
}

public enum WorkItemPatchOperationType
{
    Add
}

public class AzDOWorkItemIdentifiers
{
    [TypeProperty("Work Item Type", ObjectTypePropertyFlags.Identifier | ObjectTypePropertyFlags.Required)]
    public required WorkItemType WorkItemType { get; set; }
}

[ResourceType("AzDOWorkItem")]
public class AzDOWorkItem : AzDOWorkItemIdentifiers
{
    [TypeProperty("Azure DevOps Organization", ObjectTypePropertyFlags.Required)]
    public required string Organization { get; set; }

    [TypeProperty("Azure DevOps Project", ObjectTypePropertyFlags.Required)]
    public required string Project { get; set; }

   [TypeProperty("Work Item Type (Story, Bug, Product Backlog Item). Required for add operation.")]
    public required List<WorkItemPatchOperation> Operations { get; set; }
}

public class WorkItemPatchOperation
{
    [TypeProperty("Patch Operation", ObjectTypePropertyFlags.Required)]
    public required WorkItemPatchOperationType Operation { get; set; }

    [TypeProperty("Path of the property to be patched", ObjectTypePropertyFlags.Required)]
    public required string Path { get; set; }
    
    [TypeProperty("Value to be set for the property", ObjectTypePropertyFlags.Required)]
    public required string Value { get; set; }
}


