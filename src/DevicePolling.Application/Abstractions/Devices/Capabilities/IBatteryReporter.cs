namespace DevicePolling.Application.Abstractions.Devices.Capabilities;

public interface IBatteryReporter
{
    Task<double> GetBatteryPercentAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
