using DevicePolling.Application;
using DevicePolling.Infrastructure;
using DevicePolling.Worker.Hosting;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDevicePollingApplication();
builder.Services.AddDevicePollingInfrastructure();
builder.Services.AddHostedService<DemoPollRequestProducerHostedService>(); // Service for creating demo requests
builder.Services.AddHostedService<ProcessPollRequestsHostedService>(); // Service for reading/processing poll requests

var host = builder.Build();
await host.RunAsync().ConfigureAwait(false);
