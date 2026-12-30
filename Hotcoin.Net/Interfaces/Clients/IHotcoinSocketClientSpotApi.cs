using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using Hotcoin.Net.Objects.Models;

namespace Hotcoin.Net.Interfaces.Clients;

/// <summary>
/// Public spot subscriptions.
/// </summary>
public interface IHotcoinSocketClientSpotApi
{
    /// <summary>
    /// Subscribes to spot 24h.tickers for one symbol. See https://www.hotcoin.com/en_US/docs/?navId=1#24h-aggregate-market-data.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<HotcoinTickerUpdate>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to spot trade.bbo for one symbol. See https://www.hotcoin.com/en_US/docs/?navId=1#buy-and-sell-every-price.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(string symbol, Action<DataEvent<HotcoinBookTicker>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to spot trade.detail for one symbol. See https://www.hotcoin.com/en_US/docs/?navId=1#real-time-transaction-details.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<HotcoinTrade[]>> handler, CancellationToken ct = default);
}
