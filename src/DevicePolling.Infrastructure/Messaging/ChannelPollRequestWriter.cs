using System.Threading.Channels;
using DevicePolling.Application.Abstractions.Polling;

namespace DevicePolling.Infrastructure.Messaging;

public sealed class ChannelPollRequestWriter : IPollRequestWriter
{
    private readonly ChannelWriter<PollDeviceRequest> _inner;

    public ChannelPollRequestWriter(ChannelWriter<PollDeviceRequest> inner)
    {
        _inner = inner;
    }

    public ValueTask WriteAsync(PollDeviceRequest request, CancellationToken cancellationToken = default) =>
        _inner.WriteAsync(request, cancellationToken);

    public void Complete(Exception? error = null) => _inner.Complete(error);
}
