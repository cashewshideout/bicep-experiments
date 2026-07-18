using Bicep.Local.Extension.Host.Handlers;

public class AzDOWorkItemHandler : TypedResourceHandler<AzDOWorkItem, AzDOWorkItemIdentifiers>
{
    protected override async Task<ResourceResponse> Preview(ResourceRequest request, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;

        return GetResponse(request);
    }

    protected override async Task<ResourceResponse> CreateOrUpdate(ResourceRequest request, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        if(request.Properties.Operations != null)
        {
            var client = new AzureDevOpsClient(request.Properties.Organization);
            await client.CreateWorkItemAsync(
                request.Properties.Project,
                request.Properties.WorkItemType, 
                request.Properties.Operations);
        }
        return GetResponse(request);
    }

    protected override AzDOWorkItemIdentifiers GetIdentifiers(AzDOWorkItem properties)
        => new()
        {
            WorkItemType = properties.WorkItemType,
        };
}