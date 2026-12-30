using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Hotcoin.Net.Objects.Socket.Queries;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Objects.Socket.Subscriptions;

/// <summary>
/// Owns one spot topic, perpetual trade topic or the single all-perpetual ticker stream.
/// </summary>
internal sealed class HotcoinSubscription<T> : Subscription
{
    private readonly SocketApiClient _client;
    private readonly string _topic;
    private readonly string? _symbol;
    private readonly Action<DataEvent<T>> _handler;
    private readonly bool _spot;

    /// <summary>
    /// Routes a native topic to its typed event handler.
    /// </summary>
    internal HotcoinSubscription(ILogger logger, SocketApiClient client, string topic, string? symbol, bool spot, Action<DataEvent<T>> handler)
        : base(logger, false)
    {
        _client = client;
        _topic = topic;
        _symbol = symbol;
        _handler = handler;
        _spot = spot;
        MessageRouter = MessageRouter.CreateForEvent<HotcoinSocketUpdate<T>>(spot ? topic : topic + symbol, Handle);
    }

    private HotcoinQuery CreateQuery(bool subscribe)
    {
        if (_spot)
        {
            var request = new Dictionary<string, string> { [subscribe ? "sub" : "unsub"] = _topic };
            return new HotcoinQuery(request, "ack:" + _topic);
        }

        var action = subscribe ? "subscribe" : "unsubscribe";
        var parameters = new Dictionary<string, object>
        {
            ["biz"] = "perpetual",
            ["type"] = _topic,
            ["zip"] = false,
            ["serialize"] = false
        };
        if (_symbol != null)
            parameters["contractCode"] = _symbol;

        var message = new Dictionary<string, object>
        {
            ["event"] = action,
            ["params"] = parameters
        };
        // Successful unsubscribe replies omit contractCode even for per-contract fills.
        return new HotcoinQuery(message, action + _topic + (subscribe ? _symbol : null));
    }

    private CallResult Handle(SocketConnection connection, DateTime receiveTime, string? originalData, HotcoinSocketUpdate<T> message)
    {
        var timestamp = message.SpotTimestamp ?? message.FuturesTimestamp;
        if (timestamp.HasValue)
            _client.UpdateTimeOffset(timestamp.Value);

        _handler(new DataEvent<T>(HotcoinExchange.ExchangeName, message.Data, receiveTime, originalData)
            .WithStreamId(_topic)
            .WithSymbol(_symbol)
            .WithDataTimestamp(timestamp, _client.GetTimeOffset()));
        return CallResult.Ok();
    }

    /// <inheritdoc />
    protected override Query GetSubQuery(SocketConnection connection) => CreateQuery(true);

    /// <inheritdoc />
    protected override Query GetUnsubQuery(SocketConnection connection) => CreateQuery(false);
}
