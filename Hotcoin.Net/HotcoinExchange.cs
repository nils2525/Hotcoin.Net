using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.SharedApis;
using Hotcoin.Net.Converters;
using System.Text.Json;

namespace Hotcoin.Net;

/// <summary>
/// Hotcoin public data APIs. See https://www.hotcoin.com/en_US/api/.
/// </summary>
public static class HotcoinExchange
{
    /// <summary>
    /// Exchange name used by both transports.
    /// </summary>
    public const string ExchangeName = "Hotcoin";

    /// <summary>
    /// Largest number of independent topics verified on one connection.
    /// </summary>
    public const int SubscriptionsPerConnection = 60;

    /// <summary>
    /// Shared REST gate with request limits defined per operation.
    /// </summary>
    public static RateLimitGate RateLimiter { get; } = new(ExchangeName);

    /// <summary>
    /// Serializer options shared by both public APIs.
    /// </summary>
    internal static JsonSerializerOptions Serializer { get; } = SerializerOptions.WithConverters(HotcoinSerializerContext.Default);

    /// <summary>
    /// Formats a spot pair or perpetual contract code.
    /// </summary>
    public static string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode)
        => (tradingMode == TradingMode.Spot ? $"{baseAsset}_{quoteAsset}" : baseAsset + quoteAsset).ToLowerInvariant();
}
