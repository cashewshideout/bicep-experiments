using Microsoft.AspNetCore.Builder;
using Bicep.Local.Extension.Host.Extensions;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder();

builder.AddBicepExtensionHost(args);
builder.Services
    .AddBicepExtension()
    .WithDefaults("AzDOWorkItem", "0.0.1", isSingleton: true)
    .WithTypeAssembly(typeof(Program).Assembly)
    .WithResourceHandler<AzDOWorkItemHandler>();

var app = builder.Build();

app.MapBicepExtension();

await app.RunAsync();