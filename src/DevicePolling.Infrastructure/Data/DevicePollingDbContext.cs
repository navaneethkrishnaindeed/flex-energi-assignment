using DevicePolling.Domain.Devices;
using Microsoft.EntityFrameworkCore;

namespace DevicePolling.Infrastructure.Data;

public sealed class DevicePollingDbContext : DbContext
{
    public DevicePollingDbContext(DbContextOptions<DevicePollingDbContext> options)
        : base(options)
    {
    }

    public DbSet<DeviceState> DeviceStates => Set<DeviceState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DeviceState>();
        entity.HasKey(e => e.DeviceId);
        entity.Property(e => e.Manufacturer).HasConversion<int>();
    }
}
