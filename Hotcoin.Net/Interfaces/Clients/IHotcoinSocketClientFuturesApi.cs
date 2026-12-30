using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using Hotcoin.Net.Objects.Models;

namespace Hotcoin.Net.Interfaces.Clients;

/// <summary>
/// Public futures subscriptions.
/// </summary>
public interface IHotcoinSocketClientFuturesApi
{
    /// <summary>
    /// Subscribes to all perpetual tickers. See https://www.hotcoin.com/en_US/docs/?navId=2#ws-all-pairs-market-data.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<HotcoinFuturesTickerUpdate[]>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to futures fills for one symbol. See https://www.hotcoin.com/en_US/docs/?navId=2#ws-latest-trades.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<HotcoinFill[]>> handler, CancellationToken ct = default);
}
