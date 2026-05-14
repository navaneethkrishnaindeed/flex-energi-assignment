using DevicePolling.Domain.Devices;

namespace DevicePolling.Application.Abstractions.Devices;

public interface IDeviceStateRepository
{
    Task UpsertAsync(DeviceState deviceState, CancellationToken cancellationToken = default);
}
