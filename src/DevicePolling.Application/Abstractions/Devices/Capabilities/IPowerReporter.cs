namespace DevicePolling.Application.Abstractions.Devices.Capabilities;

public interface IPowerReporter
{
    Task<double> GetPowerDrawWattsAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
