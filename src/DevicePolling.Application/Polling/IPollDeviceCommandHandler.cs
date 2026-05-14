using DevicePolling.Application.Abstractions.Polling;

namespace DevicePolling.Application.Polling;

public interface IPollDeviceCommandHandler
{
    Task HandleAsync(PollDeviceRequest request, CancellationToken cancellationToken = default);
}
