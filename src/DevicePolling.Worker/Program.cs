using DevicePolling.Application;
using DevicePolling.Infrastructure;
using DevicePolling.Worker.Hosting;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDevicePollingApplication();
builder.Services.AddDevicePollingInfrastructure();
builder.Services.AddHostedService<DemoPollRequestProducerHostedService>();
builder.Services.AddHostedService<ProcessPollRequestsHostedService>();

var host = builder.Build();
await host.RunAsync().ConfigureAwait(false);
