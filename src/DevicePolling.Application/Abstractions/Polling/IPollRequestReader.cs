namespace DevicePolling.Application.Abstractions.Polling;

public interface IPollRequestReader
{
    ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default);

    bool TryRead(out PollDeviceRequest request);
}
