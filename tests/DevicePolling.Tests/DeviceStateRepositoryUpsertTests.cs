using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Domain.Devices;
using DevicePolling.Domain.Manufacturers;
using DevicePolling.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DevicePolling.Tests.Data;

public sealed class DeviceStateRepositoryUpsertTests
{
    [Fact]
    public async Task Upsert_SameDeviceIdTwice_KeepsSingleRowAndUpdatesValues()
    {
        var deviceId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        var services = new ServiceCollection();
        var dbName = $"upsert-{Guid.NewGuid():N}";
        services.AddDbContextFactory<DevicePollingDbContext>(options => options.UseInMemoryDatabase(dbName));
        services.AddSingleton<IDeviceStateRepository, EfDeviceStateRepository>();
        await using var provider = services.BuildServiceProvider();

        var repository = provider.GetRequiredService<IDeviceStateRepository>();

        await repository.UpsertAsync(
            new DeviceState
            {
                DeviceId = deviceId,
                Manufacturer = Manufacturer.AcmeSolar,
                BatteryPercent = 40,
                PowerDrawWatts = null,
                IsOnline = true,
                SwitchIsOn = null,
                LastUpdatedUtc = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            },
            CancellationToken.None);

        await repository.UpsertAsync(
            new DeviceState
            {
                DeviceId = deviceId,
                Manufacturer = Manufacturer.AcmeSolar,
                BatteryPercent = 88,
                PowerDrawWatts = 1200,
                IsOnline = false,
                SwitchIsOn = null,
                LastUpdatedUtc = DateTimeOffset.Parse("2026-01-02T00:00:00Z"),
            },
            CancellationToken.None);

        await using var verifyContext = await provider
            .GetRequiredService<IDbContextFactory<DevicePollingDbContext>>()
            .CreateDbContextAsync();

        var rows = verifyContext.DeviceStates.Where(e => e.DeviceId == deviceId).ToList();

        Assert.Single(rows);
        var row = rows[0];
        Assert.Equal(88, row.BatteryPercent);
        Assert.Equal(1200, row.PowerDrawWatts);
        Assert.False(row.IsOnline);
        Assert.Equal(DateTimeOffset.Parse("2026-01-02T00:00:00Z"), row.LastUpdatedUtc);
    }
}
