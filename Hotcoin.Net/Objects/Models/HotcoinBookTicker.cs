using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Best spot quotes and quantities.
/// </summary>
public sealed class HotcoinBookTicker
{
    /// <summary>
    /// [<c>symbol</c>] Symbol.
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// [<c>bid</c>] Best bid.
    /// </summary>
    [JsonPropertyName("bid")]
    public decimal? BestBid { get; set; }

    /// <summary>
    /// [<c>bidSize</c>] Bid size.
    /// </summary>
    [JsonPropertyName("bidSize")]
    public decimal? BidSize { get; set; }

    /// <summary>
    /// [<c>ask</c>] Best ask.
    /// </summary>
    [JsonPropertyName("ask")]
    public decimal? BestAsk { get; set; }

    /// <summary>
    /// [<c>askSize</c>] Ask size.
    /// </summary>
    [JsonPropertyName("askSize")]
    public decimal? AskSize { get; set; }

    /// <summary>
    /// [<c>last</c>] Last price.
    /// </summary>
    [JsonPropertyName("last")]
    public decimal? LastPrice { get; set; }
}
