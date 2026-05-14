using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Domain.Manufacturers;
using DevicePolling.Infrastructure.Devices;
using DevicePolling.Infrastructure.Devices.AcmeSolar;
using DevicePolling.Infrastructure.Devices.VoltEV;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DevicePolling.Tests.Infrastructure;

public sealed class ManufacturerConnectorFactoryTests
{
    [Fact]
    public void GetConnector_AcmeSolar_ReturnsAcmeSolarDeviceConnector()
    {
        var services = BuildServices();
        var factory = services.GetRequiredService<IManufacturerConnectorFactory>();
        var acme = services.GetRequiredService<AcmeSolarDeviceConnector>();

        var connector = factory.GetConnector(Manufacturer.AcmeSolar);

        Assert.Same(acme, connector);
    }

    [Fact]
    public void GetConnector_VoltEV_ReturnsVoltEvDeviceConnector()
    {
        var services = BuildServices();
        var factory = services.GetRequiredService<IManufacturerConnectorFactory>();
        var volt = services.GetRequiredService<VoltEvDeviceConnector>();

        var connector = factory.GetConnector(Manufacturer.VoltEV);

        Assert.Same(volt, connector);
    }

    private static ServiceProvider BuildServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<AcmeSolarDeviceConnector>();
        services.AddSingleton<VoltEvDeviceConnector>();
        services.AddSingleton<IManufacturerConnectorFactory, ManufacturerConnectorFactory>();
        return services.BuildServiceProvider();
    }
}
