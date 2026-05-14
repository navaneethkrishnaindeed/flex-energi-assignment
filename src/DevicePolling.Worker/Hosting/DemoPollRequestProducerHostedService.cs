using DevicePolling.Application.Abstractions.Polling;
using DevicePolling.Domain.Manufacturers;
using Microsoft.Extensions.Hosting;

namespace DevicePolling.Worker.Hosting;

public sealed class DemoPollRequestProducerHostedService : IHostedService
{
    private readonly IPollRequestWriter _pollRequests;

    public DemoPollRequestProducerHostedService(IPollRequestWriter pollRequests)
    {
        _pollRequests = pollRequests;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var demoMessages = new PollDeviceRequest[]
        {
            new(Guid.Parse("11111111-1111-1111-1111-111111111111"), Manufacturer.AcmeSolar),
            new(Guid.Parse("22222222-2222-2222-2222-222222222222"), Manufacturer.VoltEV),
            new(Guid.Parse("11111111-1111-1111-1111-111111111111"), Manufacturer.AcmeSolar),
        };

        foreach (var message in demoMessages)
        {
            await _pollRequests.WriteAsync(message, cancellationToken).ConfigureAwait(false);
        }

        _pollRequests.Complete();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
