using DevicePolling.Application.Polling;
using Microsoft.Extensions.DependencyInjection;

namespace DevicePolling.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddDevicePollingApplication(this IServiceCollection services)
    {
        services.AddSingleton<DeviceTelemetryCollector>();
        services.AddSingleton<IPollDeviceCommandHandler, PollDeviceCommandHandler>();

        return services;
    }
}
