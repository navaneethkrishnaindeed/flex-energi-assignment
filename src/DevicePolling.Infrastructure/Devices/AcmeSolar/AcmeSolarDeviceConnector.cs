using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Application.Abstractions.Devices.Capabilities;

namespace DevicePolling.Infrastructure.Devices.AcmeSolar;

/// <summary>
/// Stub inverter/solar gateway: battery + online status only.
/// </summary>
public sealed class AcmeSolarDeviceConnector : IDeviceConnector, IBatteryReporter, IOnlineStatusReporter
{
    public async Task<double> GetBatteryPercentAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken).ConfigureAwait(false);
        return Math.Clamp(Random.Shared.NextDouble() * 100.0, 0.0, 100.0);
    }

    public async Task<bool> GetIsOnlineAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken).ConfigureAwait(false);
        return Random.Shared.Next(0, 20) != 0;
    }

    private static async Task SimulateNetworkAsync(CancellationToken cancellationToken)
    {
        var delayMs = Random.Shared.Next(25, 120);
        await Task.Delay(delayMs, cancellationToken).ConfigureAwait(false);
    }
}
