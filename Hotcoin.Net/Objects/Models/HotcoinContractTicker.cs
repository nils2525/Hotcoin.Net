using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Perpetual market data from the public contracts list.
/// </summary>
public sealed class HotcoinContractTicker
{
    /// <summary>
    /// [<c>ask</c>] Best ask.
    /// </summary>
    [JsonPropertyName("ask")]
    public decimal? BestAsk { get; set; }

    /// <summary>
    /// [<c>baseCurrency</c>] Base currency.
    /// </summary>
    [JsonPropertyName("baseCurrency")]
    public string BaseCurrency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>baseVolume</c>] Reported volume, denominated in quote currency for inverse contracts.
    /// </summary>
    [JsonPropertyName("baseVolume")]
    public decimal BaseVolume { get; set; }

    /// <summary>
    /// [<c>bid</c>] Best bid.
    /// </summary>
    [JsonPropertyName("bid")]
    public decimal? BestBid { get; set; }

    /// <summary>
    /// [<c>contractPriceCurrency</c>] Price currency.
    /// </summary>
    [JsonPropertyName("contractPriceCurrency")]
    public string PriceCurrency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>contractType</c>] Contract type.
    /// </summary>
    [JsonPropertyName("contractType")]
    public int ContractType { get; set; }

    /// <summary>
    /// [<c>endTimestamp</c>] End time.
    /// </summary>
    [JsonPropertyName("endTimestamp")]
    public long EndTime { get; set; }

    /// <summary>
    /// [<c>fundingIntervalMinutes</c>] Funding interval minutes.
    /// </summary>
    [JsonPropertyName("fundingIntervalMinutes")]
    public int? FundingIntervalMinutes { get; set; }

    /// <summary>
    /// [<c>fundingRate</c>] Funding rate.
    /// </summary>
    [JsonPropertyName("fundingRate")]
    public decimal FundingRate { get; set; }

    /// <summary>
    /// [<c>high</c>] High.
    /// </summary>
    [JsonPropertyName("high")]
    public decimal High { get; set; }

    /// <summary>
    /// [<c>indexCurrency</c>] Index currency.
    /// </summary>
    [JsonPropertyName("indexCurrency")]
    public string IndexCurrency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>indexPrice</c>] Index price.
    /// </summary>
    [JsonPropertyName("indexPrice")]
    public decimal IndexPrice { get; set; }

    /// <summary>
    /// [<c>lastPrice</c>] Last price.
    /// </summary>
    [JsonPropertyName("lastPrice")]
    public decimal LastPrice { get; set; }

    /// <summary>
    /// [<c>longOpenInterest</c>] Long open interest.
    /// </summary>
    [JsonPropertyName("longOpenInterest")]
    public decimal? LongOpenInterest { get; set; }

    /// <summary>
    /// [<c>longOpenInterestUsd</c>] Long open interest usd.
    /// </summary>
    [JsonPropertyName("longOpenInterestUsd")]
    public decimal? LongOpenInterestUsd { get; set; }

    /// <summary>
    /// [<c>low</c>] Low.
    /// </summary>
    [JsonPropertyName("low")]
    public decimal Low { get; set; }

    /// <summary>
    /// [<c>nextFundingRate</c>] Next funding rate.
    /// </summary>
    [JsonPropertyName("nextFundingRate")]
    public decimal? NextFundingRate { get; set; }

    /// <summary>
    /// [<c>nextFundingRateTimestamp</c>] Next funding time.
    /// </summary>
    [JsonPropertyName("nextFundingRateTimestamp")]
    public long? NextFundingTime { get; set; }

    /// <summary>
    /// [<c>openInterest</c>] Open interest.
    /// </summary>
    [JsonPropertyName("openInterest")]
    public decimal OpenInterest { get; set; }

    /// <summary>
    /// [<c>openInterestUsd</c>] Open interest usd.
    /// </summary>
    [JsonPropertyName("openInterestUsd")]
    public decimal OpenInterestUsd { get; set; }

    /// <summary>
    /// [<c>productType</c>] Product type.
    /// </summary>
    [JsonPropertyName("productType")]
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// [<c>shortOpenInterest</c>] Short open interest.
    /// </summary>
    [JsonPropertyName("shortOpenInterest")]
    public decimal? ShortOpenInterest { get; set; }

    /// <summary>
    /// [<c>shortOpenInterestUsd</c>] Short open interest usd.
    /// </summary>
    [JsonPropertyName("shortOpenInterestUsd")]
    public decimal? ShortOpenInterestUsd { get; set; }

    /// <summary>
    /// [<c>startTimestamp</c>] Start time.
    /// </summary>
    [JsonPropertyName("startTimestamp")]
    public long StartTime { get; set; }

    /// <summary>
    /// [<c>targetCurrency</c>] Target currency.
    /// </summary>
    [JsonPropertyName("targetCurrency")]
    public string TargetCurrency { get; set; } = string.Empty;

    /// <summary>
    /// [<c>targetVolume</c>] Reported turnover, denominated in base units for inverse contracts.
    /// </summary>
    [JsonPropertyName("targetVolume")]
    public decimal TargetVolume { get; set; }

    /// <summary>
    /// [<c>tickerId</c>] Ticker id.
    /// </summary>
    [JsonPropertyName("tickerId")]
    public string TickerId { get; set; } = string.Empty;
}
