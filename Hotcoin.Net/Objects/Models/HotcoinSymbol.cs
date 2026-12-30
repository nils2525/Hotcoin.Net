using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Spot instrument and trading increments.
/// </summary>
public sealed class HotcoinSymbol
{
    /// <summary>
    /// [<c>baseCurrency</c>] Base currency.
    /// </summary>
    [JsonPropertyName("baseCurrency")]
    public string BaseCurrency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>quoteCurrency</c>] Quote currency.
    /// </summary>
    [JsonPropertyName("quoteCurrency")]
    public string QuoteCurrency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>pricePrecision</c>] Number of decimal places in the market price.
    /// </summary>
    [JsonPropertyName("pricePrecision")]
    public int PricePrecision { get; set; }

    /// <summary>
    /// [<c>amountPrecision</c>] Amount precision.
    /// </summary>
    [JsonPropertyName("amountPrecision")]
    public int AmountPrecision { get; set; }

    /// <summary>
    /// [<c>symbolPartition</c>] Partition.
    /// </summary>
    [JsonPropertyName("symbolPartition")]
    public string Partition { get; set; } = string.Empty;

    /// <summary>
    /// [<c>symbol</c>] Symbol.
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// [<c>state</c>] State.
    /// </summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = string.Empty;

    /// <summary>
    /// [<c>listTime</c>] Listing time.
    /// </summary>
    [JsonPropertyName("listTime")]
    public long? ListingTime { get; set; }

    /// <summary>
    /// [<c>minOrderCount</c>] Minimum quantity.
    /// </summary>
    [JsonPropertyName("minOrderCount")]
    public decimal MinimumQuantity { get; set; }

    /// <summary>
    /// [<c>maxOrderCount</c>] Maximum quantity.
    /// </summary>
    [JsonPropertyName("maxOrderCount")]
    public decimal MaximumQuantity { get; set; }

    /// <summary>
    /// [<c>minOrderPrice</c>] Minimum price.
    /// </summary>
    [JsonPropertyName("minOrderPrice")]
    public decimal MinimumPrice { get; set; }

    /// <summary>
    /// [<c>maxOrderPrice</c>] Maximum price.
    /// </summary>
    [JsonPropertyName("maxOrderPrice")]
    public decimal MaximumPrice { get; set; }

    /// <summary>
    /// [<c>minOrderAmount</c>] Minimum notional.
    /// </summary>
    [JsonPropertyName("minOrderAmount")]
    public decimal? MinimumNotional { get; set; }

    /// <summary>
    /// [<c>maxOrderAmount</c>] Maximum notional.
    /// </summary>
    [JsonPropertyName("maxOrderAmount")]
    public decimal? MaximumNotional { get; set; }

    /// <summary>
    /// [<c>assetCategory</c>] Asset category.
    /// </summary>
    [JsonPropertyName("assetCategory")]
    public string? AssetCategory { get; set; }

    /// <summary>
    /// [<c>underlying</c>] Underlying.
    /// </summary>
    [JsonPropertyName("underlying")]
    public string? Underlying { get; set; }
}
