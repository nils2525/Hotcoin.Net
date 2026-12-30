using CryptoExchange.Net.Objects;
using Hotcoin.Net.Objects.Models;

namespace Hotcoin.Net.Interfaces.Clients;

/// <summary>
/// Public futures market data.
/// </summary>
public interface IHotcoinRestClientFuturesApi
{
    /// <summary>
    /// Gets all futures contracts. See https://www.hotcoin.com/en_US/docs/?navId=2#available-contract-list.
    /// </summary>
    Task<HttpResult<HotcoinContract[]>> GetContractsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all futures tickers. See https://www.hotcoin.com/en_US/docs/?navId=2#gecko-contract-list.
    /// </summary>
    Task<HttpResult<HotcoinContractTicker[]>> GetTickersAsync(CancellationToken ct = default);
}
