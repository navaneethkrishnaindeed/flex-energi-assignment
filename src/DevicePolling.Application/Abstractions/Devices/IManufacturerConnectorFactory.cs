using DevicePolling.Domain.Manufacturers;

namespace DevicePolling.Application.Abstractions.Devices;

public interface IManufacturerConnectorFactory
{
    IDeviceConnector GetConnector(Manufacturer manufacturer);
}
