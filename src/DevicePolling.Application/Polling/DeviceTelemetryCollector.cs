using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Application.Abstractions.Devices.Capabilities;
using DevicePolling.Domain.Devices;
using DevicePolling.Domain.Manufacturers;

namespace DevicePolling.Application.Polling;

public sealed class DeviceTelemetryCollector
{
    public async Task<DeviceState> CollectAsync(
        Guid deviceId,
        Manufacturer manufacturer,
        IDeviceConnector connector,
        CancellationToken cancellationToken = default)
    {
        var state = new DeviceState
        {
            DeviceId = deviceId,
            Manufacturer = manufacturer,
            LastUpdatedUtc = DateTimeOffset.UtcNow, // Should come from the connector...
        };

        if (connector is IBatteryReporter battery)
        {
            state.BatteryPercent = await battery.GetBatteryPercentAsync(deviceId, cancellationToken).ConfigureAwait(false);
        }

        if (connector is IPowerReporter power)
        {
            state.PowerDrawWatts = await power.GetPowerDrawWattsAsync(deviceId, cancellationToken).ConfigureAwait(false);
        }

        if (connector is IOnlineStatusReporter online)
        {
            state.IsOnline = await online.GetIsOnlineAsync(deviceId, cancellationToken).ConfigureAwait(false);
        }

        if (connector is ISwitchable sw)
        {
            state.SwitchIsOn = await sw.GetSwitchIsOnAsync(deviceId, cancellationToken).ConfigureAwait(false);
        }

        return state;
    }
}
