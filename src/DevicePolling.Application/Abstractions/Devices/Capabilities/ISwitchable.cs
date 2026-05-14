namespace DevicePolling.Application.Abstractions.Devices.Capabilities;

public interface ISwitchable
{
    Task<bool> GetSwitchIsOnAsync(Guid deviceId, CancellationToken cancellationToken = default);

    Task SetSwitchAsync(Guid deviceId, bool on, CancellationToken cancellationToken = default);
}
