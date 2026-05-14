namespace DevicePolling.Application.Abstractions.Polling;

public interface IPollRequestWriter
{
    ValueTask WriteAsync(PollDeviceRequest request, CancellationToken cancellationToken = default);

    void Complete(Exception? error = null);
}
