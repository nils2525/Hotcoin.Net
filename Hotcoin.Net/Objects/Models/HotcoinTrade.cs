using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// One spot execution. The market identifier repeats between executions.
/// </summary>
public sealed class HotcoinTrade
{
    /// <summary>
    /// [<c>amount</c>] Quantity.
    /// </summary>
    [JsonPropertyName("amount")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// [<c>ts</c>] Exchange timestamp in UTC.
    /// </summary>
    [JsonPropertyName("ts")]
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// [<c>tradeId</c>] Identifier of the market.
    /// </summary>
    [JsonPropertyName("tradeId")]
    public long MarketId { get; set; }

    /// <summary>
    /// [<c>price</c>] Price.
    /// </summary>
    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    /// <summary>
    /// [<c>direction</c>] Trade direction, buy or sell.
    /// </summary>
    [JsonPropertyName("direction")]
    public string Direction { get; set; } = string.Empty;
}
