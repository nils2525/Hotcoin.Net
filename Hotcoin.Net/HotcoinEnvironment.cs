using CryptoExchange.Net.Objects;

namespace Hotcoin.Net;

/// <summary>
/// Public Hotcoin market data destinations.
/// </summary>
public sealed class HotcoinEnvironment : TradeEnvironment
{
    /// <summary>
    /// Production environment for spot and perpetual markets.
    /// </summary>
    public static HotcoinEnvironment Live { get; } = new();

    /// <summary>
    /// Spot HTTP API.
    /// </summary>
    public string SpotRestAddress => "https://api.hotcoinfin.com";

    /// <summary>
    /// Perpetual HTTP API.
    /// </summary>
    public string FuturesRestAddress => "https://api-ct.hotcoin.fit";

    /// <summary>
    /// Spot WebSocket API.
    /// </summary>
    public string SpotSocketAddress => "wss://wss.hotcoinfin.com/trade/multiple";

    /// <summary>
    /// Perpetual WebSocket API.
    /// </summary>
    public string FuturesSocketAddress => "wss://wss-ct.hotcoin.fit";

    private HotcoinEnvironment() : base(TradeEnvironmentNames.Live) { }
}
