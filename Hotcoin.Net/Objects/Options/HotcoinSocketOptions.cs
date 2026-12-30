using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace Hotcoin.Net.Objects.Options;

/// <summary>
/// Configures Hotcoin WebSocket connections.
/// </summary>
public sealed class HotcoinSocketOptions : SocketExchangeOptions<HotcoinEnvironment, HMACCredential>
{
    /// <summary>
    /// Spot market settings.
    /// </summary>
    public SocketApiOptions SpotOptions { get; } = new();

    /// <summary>
    /// Perpetual market settings.
    /// </summary>
    public SocketApiOptions FuturesOptions { get; } = new();

    /// <summary>
    /// Uses the public live endpoints by default.
    /// </summary>
    public HotcoinSocketOptions()
    {
        Environment = HotcoinEnvironment.Live;
        SocketSubscriptionsCombineTarget = HotcoinExchange.SubscriptionsPerConnection;
        SocketIndividualSubscriptionCombineTarget = HotcoinExchange.SubscriptionsPerConnection;
    }
}
