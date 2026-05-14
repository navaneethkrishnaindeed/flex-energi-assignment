namespace DevicePolling.Application.Abstractions.Devices.Capabilities;

public interface IOnlineStatusReporter
{
    Task<bool> GetIsOnlineAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
