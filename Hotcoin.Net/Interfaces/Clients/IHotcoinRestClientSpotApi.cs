using CryptoExchange.Net.Objects;
using Hotcoin.Net.Objects.Models;

namespace Hotcoin.Net.Interfaces.Clients;

/// <summary>
/// Public spot market data.
/// </summary>
public interface IHotcoinRestClientSpotApi
{
    /// <summary>
    /// Gets all spot currencies. See https://www.hotcoin.com/en_US/docs/?navId=1#get-the-currency-list.
    /// </summary>
    Task<HttpResult<HotcoinCurrency[]>> GetCurrenciesAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all spot symbols. See https://www.hotcoin.com/en_US/docs/?navId=1#get-all-trade-pairs.
    /// </summary>
    Task<HttpResult<HotcoinSymbol[]>> GetSymbolsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all spot tickers. See https://www.hotcoin.com/en_US/docs/?navId=1#real-time-ticker-data.
    /// </summary>
    Task<HttpResult<HotcoinTicker[]>> GetTickersAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the requested spot ticker. See https://www.hotcoin.com/en_US/docs/?navId=1#real-time-ticker-data.
    /// </summary>
    Task<HttpResult<HotcoinTicker[]>> GetTickerAsync(string symbol, CancellationToken ct = default);
}
