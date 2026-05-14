using DevicePolling.Application.Abstractions.Polling;
using DevicePolling.Application.Polling;
using Microsoft.Extensions.Hosting;

namespace DevicePolling.Worker.Hosting;

public sealed class ProcessPollRequestsHostedService : BackgroundService
{
    private readonly IPollRequestReader _pollRequests;
    private readonly IPollDeviceCommandHandler _pollDevice;
    private readonly IHostApplicationLifetime _lifetime;

    public ProcessPollRequestsHostedService(
        IPollRequestReader pollRequests,
        IPollDeviceCommandHandler pollDevice,
        IHostApplicationLifetime lifetime)
    {
        _pollRequests = pollRequests;
        _pollDevice = pollDevice;
        _lifetime = lifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (await _pollRequests.WaitToReadAsync(stoppingToken).ConfigureAwait(false))
            {
                Dictionary<int, PollDeviceRequest> pending = new Dictionary<int, PollDeviceRequest>();
                for (var i = 0; _pollRequests.TryRead(out var request); i++)
                {
                    pending[i] = request;
                }

                for (var i = 0; i < pending.Count; i++)
                {
                    var request = pending[i];
                    try
                    {
                        await _pollDevice.HandleAsync(request, stoppingToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception)
                    {
                        // Connector or repository failures must not stop the worker.
                    }
                }
            }
        }
        finally
        {
            _lifetime.StopApplication();
        }
    }
}
