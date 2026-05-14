using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Domain.Devices;
using Microsoft.EntityFrameworkCore;

namespace DevicePolling.Infrastructure.Data;

public sealed class EfDeviceStateRepository : IDeviceStateRepository
{
    private readonly IDbContextFactory<DevicePollingDbContext> _dbFactory;

    public EfDeviceStateRepository(IDbContextFactory<DevicePollingDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task UpsertAsync(DeviceState incoming, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        var existing = await db.DeviceStates
            .SingleOrDefaultAsync(e => e.DeviceId == incoming.DeviceId, cancellationToken)
            .ConfigureAwait(false);

        if (existing is null)
        {
            db.DeviceStates.Add(incoming);
        }
        else
        {
            existing.Manufacturer = incoming.Manufacturer;
            existing.BatteryPercent = incoming.BatteryPercent;
            existing.PowerDrawWatts = incoming.PowerDrawWatts;
            existing.IsOnline = incoming.IsOnline;
            existing.SwitchIsOn = incoming.SwitchIsOn;
            existing.LastUpdatedUtc = incoming.LastUpdatedUtc;
        }

        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
