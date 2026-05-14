using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Application.Abstractions.Devices.Capabilities;

namespace DevicePolling.Infrastructure.Devices.VoltEV;

/// <summary>
/// Stub EV charger/vehicle gateway: power draw, online status, and switching.
/// </summary>
public sealed class VoltEvDeviceConnector : IDeviceConnector, IPowerReporter, IOnlineStatusReporter, ISwitchable
{
    private readonly Dictionary<Guid, bool> _switchState = new();

    public async Task<double> GetPowerDrawWattsAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken).ConfigureAwait(false);
        return Random.Shared.Next(0, 11_500);
    }

    public async Task<bool> GetIsOnlineAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    public async Task<bool> GetSwitchIsOnAsync(Guid deviceId, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken).ConfigureAwait(false);
        return _switchState.TryGetValue(deviceId, out var on) && on;
    }

    public async Task SetSwitchAsync(Guid deviceId, bool on, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkAsync(cancellationToken).ConfigureAwait(false);
        _switchState[deviceId] = on;
    }

    private static async Task SimulateNetworkAsync(CancellationToken cancellationToken)
    {
        var delayMs = Random.Shared.Next(30, 150);
        await Task.Delay(delayMs, cancellationToken).ConfigureAwait(false);
    }
}
