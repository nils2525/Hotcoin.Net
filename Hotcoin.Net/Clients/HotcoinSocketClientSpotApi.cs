using CryptoExchange.Net;
using CryptoExchange.Net.Sockets.Default;
using System.Net.WebSockets;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Models;
using Hotcoin.Net.Objects.Options;
using Hotcoin.Net.Objects.Socket.Subscriptions;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Clients;

/// <inheritdoc />
internal sealed class HotcoinSocketClientSpotApi : HotcoinSocketApi, IHotcoinSocketClientSpotApi
{
    /// <summary>
    /// Configures the spot heartbeat.
    /// </summary>
    internal HotcoinSocketClientSpotApi(ILoggerFactory? logger, HotcoinSocketOptions options)
        : base(logger, options.Environment.SpotSocketAddress, options, options.SpotOptions)
    {
        AddSystemSubscription(new HotcoinHeartbeatSubscription(_logger));
    }

    /// <inheritdoc />
    public override ReadOnlySpan<byte> PreprocessStreamMessage(SocketConnection connection, WebSocketMessageType type, ReadOnlySpan<byte> data)
        => type == WebSocketMessageType.Binary ? data.DecompressGzip() : data;

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<HotcoinTickerUpdate>> handler, CancellationToken ct = default)
        => SubscribeAsync(new HotcoinSubscription<HotcoinTickerUpdate>(_logger, this, $"market.{symbol}.24h.tickers", symbol, true, handler), ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(string symbol, Action<DataEvent<HotcoinBookTicker>> handler, CancellationToken ct = default)
        => SubscribeAsync(new HotcoinSubscription<HotcoinBookTicker>(_logger, this, $"market.{symbol}.trade.bbo", symbol, true, handler), ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<HotcoinTrade[]>> handler, CancellationToken ct = default)
        => SubscribeAsync(new HotcoinSubscription<HotcoinTrade[]>(_logger, this, $"market.{symbol}.trade.detail", symbol, true, handler), ct);
}
