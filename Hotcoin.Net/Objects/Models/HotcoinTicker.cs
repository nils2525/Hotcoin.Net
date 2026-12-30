using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Spot rolling statistics and top of book.
/// </summary>
public sealed class HotcoinTicker
{
    /// <summary>
    /// [<c>symbol</c>] Symbol.
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// [<c>last</c>] Last price.
    /// </summary>
    [JsonPropertyName("last")]
    public decimal LastPrice { get; set; }

    /// <summary>
    /// [<c>buy</c>] Best bid.
    /// </summary>
    [JsonPropertyName("buy")]
    public decimal? BestBid { get; set; }

    /// <summary>
    /// [<c>sell</c>] Best ask.
    /// </summary>
    [JsonPropertyName("sell")]
    public decimal? BestAsk { get; set; }

    /// <summary>
    /// [<c>high</c>] High.
    /// </summary>
    [JsonPropertyName("high")]
    public decimal High { get; set; }

    /// <summary>
    /// [<c>low</c>] Low.
    /// </summary>
    [JsonPropertyName("low")]
    public decimal Low { get; set; }

    /// <summary>
    /// [<c>vol</c>] Volume in base units.
    /// </summary>
    [JsonPropertyName("vol")]
    public decimal BaseVolume { get; set; }

    /// <summary>
    /// [<c>change</c>] Rolling percentage change.
    /// </summary>
    [JsonPropertyName("change")]
    public decimal ChangePercent { get; set; }

    /// <summary>
    /// [<c>open</c>] Open.
    /// </summary>
    [JsonPropertyName("open")]
    public decimal Open { get; set; }

    /// <summary>
    /// [<c>amount</c>] Quote volume.
    /// </summary>
    [JsonPropertyName("amount")]
    public decimal QuoteVolume { get; set; }

    /// <summary>
    /// [<c>ts</c>] Exchange timestamp in UTC.
    /// </summary>
    [JsonPropertyName("ts")]
    public DateTime Timestamp { get; set; }
}
