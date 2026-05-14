using System.Threading.Channels;
using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Application.Abstractions.Polling;
using DevicePolling.Infrastructure.Data;
using DevicePolling.Infrastructure.Devices;
using DevicePolling.Infrastructure.Devices.AcmeSolar;
using DevicePolling.Infrastructure.Devices.VoltEV;
using DevicePolling.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevicePolling.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddDevicePollingInfrastructure(
        this IServiceCollection services,
        string inMemoryDatabaseName = "device-polling")
    {
        services.AddDbContextFactory<DevicePollingDbContext>(options =>
            options.UseInMemoryDatabase(inMemoryDatabaseName));

        services.AddSingleton<AcmeSolarDeviceConnector>();
        services.AddSingleton<VoltEvDeviceConnector>();
        services.AddSingleton<IManufacturerConnectorFactory, ManufacturerConnectorFactory>();
        services.AddSingleton<IDeviceStateRepository, EfDeviceStateRepository>();

        var channel = Channel.CreateBounded<PollDeviceRequest>(new BoundedChannelOptions(64)
        {
            SingleReader = true,
            SingleWriter = true,
            FullMode = BoundedChannelFullMode.Wait,
        });

        services.AddSingleton(channel.Reader);
        services.AddSingleton(channel.Writer);

        services.AddSingleton<IPollRequestReader>(sp =>
            new ChannelPollRequestReader(sp.GetRequiredService<ChannelReader<PollDeviceRequest>>()));

        services.AddSingleton<IPollRequestWriter>(sp =>
            new ChannelPollRequestWriter(sp.GetRequiredService<ChannelWriter<PollDeviceRequest>>()));

        return services;
    }
}
