using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Application.Abstractions.Devices.Capabilities;
using DevicePolling.Application.Polling;
using DevicePolling.Domain.Manufacturers;
using DevicePolling.Infrastructure.Devices.AcmeSolar;
using Xunit;

namespace DevicePolling.Tests.Application;

public sealed class CapabilityHandlingTests
{
    [Fact]
    public async Task CollectAsync_OnlineOnlyConnector_DoesNotThrowAndLeavesUnsupportedFieldsNull()
    {
        var collector = new DeviceTelemetryCollector();
        var connector = new OnlineOnlyConnector();
        var deviceId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        var state = await collector.CollectAsync(deviceId, Manufacturer.VoltEV, connector, CancellationToken.None);

        Assert.Equal(deviceId, state.DeviceId);
        Assert.True(state.IsOnline);
        Assert.Null(state.BatteryPercent);
        Assert.Null(state.PowerDrawWatts);
        Assert.Null(state.SwitchIsOn);
    }

    [Fact]
    public async Task CollectAsync_AcmeSolar_DoesNotPopulatePowerOrSwitch()
    {
        var collector = new DeviceTelemetryCollector();
        var connector = new AcmeSolarDeviceConnector();
        var deviceId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

        var state = await collector.CollectAsync(deviceId, Manufacturer.AcmeSolar, connector, CancellationToken.None);

        Assert.NotNull(state.BatteryPercent);
        Assert.NotNull(state.IsOnline);
        Assert.Null(state.PowerDrawWatts);
        Assert.Null(state.SwitchIsOn);
    }

    private sealed class OnlineOnlyConnector : IDeviceConnector, IOnlineStatusReporter
    {
        public Task<bool> GetIsOnlineAsync(Guid deviceId, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }
}
