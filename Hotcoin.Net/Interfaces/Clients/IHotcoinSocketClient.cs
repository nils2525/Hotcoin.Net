using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;

namespace Hotcoin.Net.Interfaces.Clients;

/// <summary>
/// Hotcoin WebSocket market data.
/// </summary>
public interface IHotcoinSocketClient : ISocketClient<HMACCredential>
{
    /// <summary>
    /// Spot market data.
    /// </summary>
    IHotcoinSocketClientSpotApi SpotApi { get; }

    /// <summary>
    /// Perpetual market data.
    /// </summary>
    IHotcoinSocketClientFuturesApi FuturesApi { get; }
}
