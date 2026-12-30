using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// A live or test perpetual contract with its native denomination.
/// </summary>
public sealed class HotcoinContract
{
    /// <summary>
    /// [<c>amount24</c>] Contract volume.
    /// </summary>
    [JsonPropertyName("amount24")]
    public decimal ContractVolume { get; set; }

    /// <summary>
    /// [<c>assetCategory</c>] Asset category.
    /// </summary>
    [JsonPropertyName("assetCategory")]
    public string? AssetCategory { get; set; }

    /// <summary>
    /// [<c>base</c>] Currency used as collateral.
    /// </summary>
    [JsonPropertyName("base")]
    public string Collateral { get; set; } = string.Empty;

    /// <summary>
    /// [<c>baseDisplayName</c>] Collateral display name.
    /// </summary>
    [JsonPropertyName("baseDisplayName")]
    public string CollateralDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// [<c>bizType</c>] Business type.
    /// </summary>
    [JsonPropertyName("bizType")]
    public string? BusinessType { get; set; }

    /// <summary>
    /// [<c>code</c>] Code.
    /// </summary>
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// [<c>codeDisplayName</c>] Display name.
    /// </summary>
    [JsonPropertyName("codeDisplayName")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// [<c>countDownTimeInterval</c>] Countdown interval.
    /// </summary>
    [JsonPropertyName("countDownTimeInterval")]
    public string? CountdownInterval { get; set; }

    /// <summary>
    /// [<c>dealProtectStatus</c>] Deal protection status.
    /// </summary>
    [JsonPropertyName("dealProtectStatus")]
    public int? DealProtectionStatus { get; set; }

    /// <summary>
    /// [<c>direction</c>] Contract direction, 0 for linear and 1 for inverse.
    /// </summary>
    [JsonPropertyName("direction")]
    public int Direction { get; set; }

    /// <summary>
    /// [<c>env</c>] Environment.
    /// </summary>
    [JsonPropertyName("env")]
    public int Environment { get; set; }

    /// <summary>
    /// [<c>fluctuation</c>] Rolling percentage change.
    /// </summary>
    [JsonPropertyName("fluctuation")]
    public decimal ChangePercent { get; set; }

    /// <summary>
    /// [<c>fund</c>] Funding rate.
    /// </summary>
    [JsonPropertyName("fund")]
    public decimal FundingRate { get; set; }

    /// <summary>
    /// [<c>guaranteedStopLossRate</c>] Guaranteed stop loss rate.
    /// </summary>
    [JsonPropertyName("guaranteedStopLossRate")]
    public decimal? GuaranteedStopLossRate { get; set; }

    /// <summary>
    /// [<c>guaranteedStopLossStatus</c>] Guaranteed stop loss status.
    /// </summary>
    [JsonPropertyName("guaranteedStopLossStatus")]
    public int? GuaranteedStopLossStatus { get; set; }

    /// <summary>
    /// [<c>high</c>] High.
    /// </summary>
    [JsonPropertyName("high")]
    public decimal High { get; set; }

    /// <summary>
    /// [<c>indexBase</c>] Underlying asset code for the traded pair.
    /// </summary>
    [JsonPropertyName("indexBase")]
    public string IndexBase { get; set; } = string.Empty;

    /// <summary>
    /// [<c>indexBaseAppLogo</c>] Index base app logo.
    /// </summary>
    [JsonPropertyName("indexBaseAppLogo")]
    public string? IndexBaseAppLogo { get; set; }

    /// <summary>
    /// [<c>indexBaseDisplayName</c>] Index base display name.
    /// </summary>
    [JsonPropertyName("indexBaseDisplayName")]
    public string IndexBaseDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// [<c>indexBaseWebLogo</c>] Index base web logo.
    /// </summary>
    [JsonPropertyName("indexBaseWebLogo")]
    public string? IndexBaseWebLogo { get; set; }

    /// <summary>
    /// [<c>indexPrice</c>] Index price.
    /// </summary>
    [JsonPropertyName("indexPrice")]
    public decimal IndexPrice { get; set; }

    /// <summary>
    /// [<c>lastCny</c>] Last cny.
    /// </summary>
    [JsonPropertyName("lastCny")]
    public string? LastCny { get; set; }

    /// <summary>
    /// [<c>liquidationTime</c>] Settlement time.
    /// </summary>
    [JsonPropertyName("liquidationTime")]
    public long? SettlementTime { get; set; }

    /// <summary>
    /// [<c>low</c>] Low.
    /// </summary>
    [JsonPropertyName("low")]
    public decimal Low { get; set; }

    /// <summary>
    /// [<c>marginDigit</c>] Margin precision.
    /// </summary>
    [JsonPropertyName("marginDigit")]
    public int? MarginPrecision { get; set; }

    /// <summary>
    /// [<c>markPrice</c>] Mark price.
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal MarkPrice { get; set; }

    /// <summary>
    /// [<c>marketPriceDigit</c>] Number of decimal places in the market price.
    /// </summary>
    [JsonPropertyName("marketPriceDigit")]
    public int PricePrecision { get; set; }

    /// <summary>
    /// [<c>martingaleStatus</c>] Martingale status.
    /// </summary>
    [JsonPropertyName("martingaleStatus")]
    public int? MartingaleStatus { get; set; }

    /// <summary>
    /// [<c>maxLever</c>] Maximum leverage.
    /// </summary>
    [JsonPropertyName("maxLever")]
    public int MaximumLeverage { get; set; }

    /// <summary>
    /// [<c>minQuoteDigit</c>] Minimum quote digits.
    /// </summary>
    [JsonPropertyName("minQuoteDigit")]
    public int MinimumQuoteDigits { get; set; }

    /// <summary>
    /// [<c>minTradeDigit</c>] Minimum trade digits.
    /// </summary>
    [JsonPropertyName("minTradeDigit")]
    public int MinimumTradeDigits { get; set; }

    /// <summary>
    /// [<c>minTradeUnit</c>] Minimum contracts.
    /// </summary>
    [JsonPropertyName("minTradeUnit")]
    public decimal MinimumContracts { get; set; }

    /// <summary>
    /// [<c>nextLiquidationInterval</c>] Next settlement interval.
    /// </summary>
    [JsonPropertyName("nextLiquidationInterval")]
    public long? NextSettlementInterval { get; set; }

    /// <summary>
    /// [<c>openTradeTime</c>] Trading start time.
    /// </summary>
    [JsonPropertyName("openTradeTime")]
    public long? TradingStartTime { get; set; }

    /// <summary>
    /// [<c>preDeliveryPrice</c>] Pre delivery price.
    /// </summary>
    [JsonPropertyName("preDeliveryPrice")]
    public string? PreDeliveryPrice { get; set; }

    /// <summary>
    /// [<c>price</c>] Last price.
    /// </summary>
    [JsonPropertyName("price")]
    public decimal LastPrice { get; set; }

    /// <summary>
    /// [<c>quote</c>] Quote.
    /// </summary>
    [JsonPropertyName("quote")]
    public string Quote { get; set; } = string.Empty;

    /// <summary>
    /// [<c>quoteDisplayName</c>] Quote display name.
    /// </summary>
    [JsonPropertyName("quoteDisplayName")]
    public string QuoteDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// [<c>size24</c>] Turnover.
    /// </summary>
    [JsonPropertyName("size24")]
    public decimal Turnover { get; set; }

    /// <summary>
    /// [<c>totalPosition</c>] Total position.
    /// </summary>
    [JsonPropertyName("totalPosition")]
    public decimal TotalPosition { get; set; }

    /// <summary>
    /// [<c>totalPositionAmount</c>] Open interest contracts.
    /// </summary>
    [JsonPropertyName("totalPositionAmount")]
    public decimal? OpenInterestContracts { get; set; }

    /// <summary>
    /// [<c>totalPositionUsd</c>] Open interest usd.
    /// </summary>
    [JsonPropertyName("totalPositionUsd")]
    public decimal? OpenInterestUsd { get; set; }

    /// <summary>
    /// [<c>tradeStatus</c>] Trade status.
    /// </summary>
    [JsonPropertyName("tradeStatus")]
    public int? TradeStatus { get; set; }

    /// <summary>
    /// [<c>type</c>] Contract type.
    /// </summary>
    [JsonPropertyName("type")]
    public string? ContractType { get; set; }

    /// <summary>
    /// [<c>underlying</c>] Underlying.
    /// </summary>
    [JsonPropertyName("underlying")]
    public string? Underlying { get; set; }

    /// <summary>
    /// [<c>unitAmount</c>] Base units per linear contract or quote units per inverse contract.
    /// </summary>
    [JsonPropertyName("unitAmount")]
    public decimal ContractSize { get; set; }
}
