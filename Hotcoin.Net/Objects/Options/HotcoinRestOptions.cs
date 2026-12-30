using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace Hotcoin.Net.Objects.Options;

/// <summary>
/// Configures Hotcoin REST connections.
/// </summary>
public sealed class HotcoinRestOptions : RestExchangeOptions<HotcoinEnvironment, HMACCredential>
{
    /// <summary>
    /// Spot market settings.
    /// </summary>
    public RestApiOptions SpotOptions { get; } = new();

    /// <summary>
    /// Perpetual market settings.
    /// </summary>
    public RestApiOptions FuturesOptions { get; } = new();

    /// <summary>
    /// Uses the public live endpoints by default.
    /// </summary>
    public HotcoinRestOptions()
    {
        Environment = HotcoinEnvironment.Live;
    }
}
