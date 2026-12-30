using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Spot ticker statistics. The opening snapshot can omit the open price.
/// </summary>
public sealed class HotcoinTickerUpdate
{
    /// <summary>
    /// [<c>sellShortName</c>] Base asset.
    /// </summary>
    [JsonPropertyName("sellShortName")]
    public string BaseAsset { get; set; } = string.Empty;

    /// <summary>
    /// [<c>sellSymbol</c>] Base symbol.
    /// </summary>
    [JsonPropertyName("sellSymbol")]
    public string BaseSymbol { get; set; } = string.Empty;

    /// <summary>
    /// [<c>buyShortName</c>] Quote asset.
    /// </summary>
    [JsonPropertyName("buyShortName")]
    public string QuoteAsset { get; set; } = string.Empty;

    /// <summary>
    /// [<c>buySymbol</c>] Quote symbol.
    /// </summary>
    [JsonPropertyName("buySymbol")]
    public string QuoteSymbol { get; set; } = string.Empty;

    /// <summary>
    /// [<c>high</c>] High.
    /// </summary>
    [JsonPropertyName("high")]
    public decimal High { get; set; }

    /// <summary>
    /// [<c>open</c>] Open.
    /// </summary>
    [JsonPropertyName("open")]
    public decimal? Open { get; set; }

    /// <summary>
    /// [<c>low</c>] Low.
    /// </summary>
    [JsonPropertyName("low")]
    public decimal Low { get; set; }

    /// <summary>
    /// [<c>close</c>] Close.
    /// </summary>
    [JsonPropertyName("close")]
    public decimal Close { get; set; }

    /// <summary>
    /// [<c>volume</c>] Volume in base units.
    /// </summary>
    [JsonPropertyName("volume")]
    public decimal BaseVolume { get; set; }

    /// <summary>
    /// [<c>amount</c>] Quote volume.
    /// </summary>
    [JsonPropertyName("amount")]
    public decimal? QuoteVolume { get; set; }

    /// <summary>
    /// [<c>change</c>] Rolling percentage change.
    /// </summary>
    [JsonPropertyName("change")]
    public decimal ChangePercent { get; set; }

    /// <summary>
    /// [<c>cny</c>] Cny price.
    /// </summary>
    [JsonPropertyName("cny")]
    public decimal? CnyPrice { get; set; }

    /// <summary>
    /// [<c>tradeId</c>] Identifier of the market.
    /// </summary>
    [JsonPropertyName("tradeId")]
    public long MarketId { get; set; }

    /// <summary>
    /// [<c>last</c>] Last price.
    /// </summary>
    [JsonPropertyName("last")]
    public decimal LastPrice { get; set; }

    /// <summary>
    /// [<c>imageUrl</c>] Image url.
    /// </summary>
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// [<c>netValue</c>] Net value.
    /// </summary>
    [JsonPropertyName("netValue")]
    public decimal? NetValue { get; set; }

    /// <summary>
    /// [<c>isFiatConvert</c>] Fiat conversion.
    /// </summary>
    [JsonPropertyName("isFiatConvert")]
    public bool? FiatConversion { get; set; }
}
