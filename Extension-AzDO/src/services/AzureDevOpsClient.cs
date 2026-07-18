using Azure.Core;
using Azure.Identity;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi;
using Microsoft.VisualStudio.Services.OAuth;
using Microsoft.VisualStudio.Services.WebApi;
using Microsoft.VisualStudio.Services.WebApi.Patch;
using Microsoft.VisualStudio.Services.WebApi.Patch.Json;

public class AzureDevOpsClient
{
    private readonly VssConnection _connection;
    private readonly WorkItemTrackingHttpClient _witClient;

    public AzureDevOpsClient(string organization)
    {
        _connection = CreateConnectionAsync(organization).GetAwaiter().GetResult();
        _witClient = _connection.GetClient<WorkItemTrackingHttpClient>();
    }

    public async Task CreateWorkItemAsync(string project, WorkItemType workItemType, List<WorkItemPatchOperation> patchOperations)
    {
        await _witClient.CreateWorkItemAsync(ToJsonPatchDocument(patchOperations), project, ToAzureDevOpsWorkItemType(workItemType));
    }

    private static async Task<VssConnection> CreateConnectionAsync(string organization)
    {
        var credentials = new DefaultAzureCredential();
        var tokenRequestContext = new TokenRequestContext(
            ["https://app.vssps.visualstudio.com/.default"]
        );

        var accessToken = await credentials.GetTokenAsync(tokenRequestContext);
        var vssCredentials = new VssOAuthAccessTokenCredential(accessToken.Token);
        return new VssConnection(
            new Uri($"https://dev.azure.com/{organization}"), vssCredentials
        );
    }

    private static JsonPatchDocument ToJsonPatchDocument(List<WorkItemPatchOperation> patchOperations)
    {
        var document = new JsonPatchDocument();
        foreach (var operation in patchOperations)
        {
            document.Add(new JsonPatchOperation
            {
                Operation = operation.Operation switch
                {
                    WorkItemPatchOperationType.Add => Operation.Add,
                    _ => throw new InvalidOperationException($"Unsupported operation: {operation.Operation}")
                },
                Path = operation.Path,
                Value = operation.Value
            });
        }
        return document;
    }

    private static string ToAzureDevOpsWorkItemType(WorkItemType workItemType)
        => workItemType switch
        {
            WorkItemType.Story => "Story",
            WorkItemType.Bug => "Bug",
            WorkItemType.ProductBacklogItem => "Product Backlog Item",
            _ => throw new InvalidOperationException($"Unsupported work item type: {workItemType}")
        };
}