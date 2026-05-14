using DevicePolling.Application.Abstractions.Devices;
using DevicePolling.Application.Abstractions.Polling;

namespace DevicePolling.Application.Polling;

public sealed class PollDeviceCommandHandler : IPollDeviceCommandHandler
{
    private readonly IManufacturerConnectorFactory _connectorFactory;
    private readonly DeviceTelemetryCollector _telemetryCollector;
    private readonly IDeviceStateRepository _deviceStates;

    public PollDeviceCommandHandler(
        IManufacturerConnectorFactory connectorFactory,
        DeviceTelemetryCollector telemetryCollector,
        IDeviceStateRepository deviceStates)
    {
        _connectorFactory = connectorFactory;
        _telemetryCollector = telemetryCollector;
        _deviceStates = deviceStates;
    }

    public async Task HandleAsync(PollDeviceRequest request, CancellationToken cancellationToken = default)
    {
        var connector = _connectorFactory.GetConnector(request.Manufacturer);
        var state = await _telemetryCollector
            .CollectAsync(request.DeviceId, request.Manufacturer, connector, cancellationToken)
            .ConfigureAwait(false);

        await _deviceStates.UpsertAsync(state, cancellationToken).ConfigureAwait(false);
    }
}
