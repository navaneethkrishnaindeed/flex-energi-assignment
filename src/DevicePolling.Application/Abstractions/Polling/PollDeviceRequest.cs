using DevicePolling.Domain.Manufacturers;

namespace DevicePolling.Application.Abstractions.Polling;

public readonly record struct PollDeviceRequest(Guid DeviceId, Manufacturer Manufacturer);
