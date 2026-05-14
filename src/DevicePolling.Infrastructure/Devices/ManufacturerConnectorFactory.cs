using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Domain.Manufacturers;
using DevicePolling.Infrastructure.Devices.AcmeSolar;
using DevicePolling.Infrastructure.Devices.VoltEV;

namespace DevicePolling.Infrastructure.Devices;

/// <summary>
/// Resolves connectors using explicit constructor injection (not <see cref="System.IServiceProvider"/> as a service locator).
/// </summary>
public sealed class ManufacturerConnectorFactory : IManufacturerConnectorFactory
{
    private readonly AcmeSolarDeviceConnector _acmeSolar;
    private readonly VoltEvDeviceConnector _voltEv;

    public ManufacturerConnectorFactory(AcmeSolarDeviceConnector acmeSolar, VoltEvDeviceConnector voltEv)
    {
        _acmeSolar = acmeSolar;
        _voltEv = voltEv;
    }

    public IDeviceConnector GetConnector(Manufacturer manufacturer) =>
        manufacturer switch
        {
            Manufacturer.AcmeSolar => _acmeSolar,
            Manufacturer.VoltEV => _voltEv,
            _ => throw new ArgumentOutOfRangeException(nameof(manufacturer), manufacturer, null),
        };
}
