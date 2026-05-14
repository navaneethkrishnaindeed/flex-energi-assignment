using DevicePolling.Domain.Manufacturers;

namespace DevicePolling.Domain.Devices;

/// <summary>
/// Current snapshot of a device (aggregate read model for polling).
/// </summary>
public sealed class DeviceState
{
    public Guid DeviceId { get; init; }

    public Manufacturer Manufacturer { get; set; }

    public double? BatteryPercent { get; set; }

    public double? PowerDrawWatts { get; set; }

    public bool? IsOnline { get; set; }

    public bool? SwitchIsOn { get; set; }

    public DateTimeOffset LastUpdatedUtc { get; set; }
}
