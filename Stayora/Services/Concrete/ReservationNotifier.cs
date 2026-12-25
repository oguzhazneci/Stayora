using System.Threading.Channels;
using Microsoft.Extensions.Options;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class ReservationNotifier(IOptions<EmailSettings> options, ILogger<ReservationNotifier> logger) : IReservationNotifier
{
    private readonly Channel<ReservationEmailJob> _channel = Channel.CreateBounded<ReservationEmailJob>(new BoundedChannelOptions(500) { SingleReader = true });

    public ChannelReader<ReservationEmailJob> Reader => _channel.Reader;

    public void Notify(ReservationEmail kind, string reservationId)
    {
        if (!options.Value.IsConfigured) return;
        if (!_channel.Writer.TryWrite(new ReservationEmailJob(kind, reservationId))) logger.LogWarning("E-mail queue is full; {Kind} for reservation {ReservationId} was dropped.", kind, reservationId);
    }
}
