using System.Threading.Channels;
using DevicePolling.Application.Abstractions.Polling;

namespace DevicePolling.Infrastructure.Messaging;

public sealed class ChannelPollRequestReader : IPollRequestReader
{
    private readonly ChannelReader<PollDeviceRequest> _inner;

    public ChannelPollRequestReader(ChannelReader<PollDeviceRequest> inner)
    {
        _inner = inner;
    }

    public ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default) =>
        _inner.WaitToReadAsync(cancellationToken);

    public bool TryRead(out PollDeviceRequest request) => _inner.TryRead(out request);
}
