using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;

namespace Hotcoin.Net.Interfaces.Clients;

/// <summary>
/// Hotcoin REST market data.
/// </summary>
public interface IHotcoinRestClient : IRestClient<HMACCredential>
{
    /// <summary>
    /// Spot market data.
    /// </summary>
    IHotcoinRestClientSpotApi SpotApi { get; }

    /// <summary>
    /// Perpetual market data.
    /// </summary>
    IHotcoinRestClientFuturesApi FuturesApi { get; }
}
