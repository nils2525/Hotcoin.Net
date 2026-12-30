using Hotcoin.Net.Objects.Socket.Queries;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Models;
using Hotcoin.Net.Objects.Options;
using Hotcoin.Net.Objects.Socket.Subscriptions;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Clients;

/// <inheritdoc />
internal sealed class HotcoinSocketClientFuturesApi : HotcoinSocketApi, IHotcoinSocketClientFuturesApi
{
    /// <summary>
    /// Configures the futures heartbeat.
    /// </summary>
    internal HotcoinSocketClientFuturesApi(ILoggerFactory? logger, HotcoinSocketOptions options)
        : base(logger, options.Environment.FuturesSocketAddress, options, options.FuturesOptions)
    {
        RegisterPeriodicQuery("Ping", TimeSpan.FromSeconds(30), _ => new HotcoinPingQuery(), (connection, result) =>
        {
            if (!result.Success)
                _ = connection.TriggerReconnectAsync();
        });
    }

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<HotcoinFuturesTickerUpdate[]>> handler, CancellationToken ct = default)
        => SubscribeAsync(new HotcoinSubscription<HotcoinFuturesTickerUpdate[]>(_logger, this, "tickers", null, false, handler), ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<HotcoinFill[]>> handler, CancellationToken ct = default)
        => SubscribeAsync(new HotcoinSubscription<HotcoinFill[]>(_logger, this, "fills", symbol, false, handler), ct);
}
