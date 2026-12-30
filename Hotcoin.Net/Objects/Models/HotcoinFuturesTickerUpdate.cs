using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Perpetual statistics in the all-market socket stream.
/// </summary>
[JsonConverter(typeof(ArrayConverter<HotcoinFuturesTickerUpdate>))]
public sealed class HotcoinFuturesTickerUpdate
{
    /// <summary>
    /// [<c>0</c>] Timestamp milliseconds.
    /// </summary>
    [ArrayProperty(0)]
    public long TimestampMilliseconds { get; set; }

    /// <summary>
    /// [<c>1</c>] High.
    /// </summary>
    [ArrayProperty(1)]
    public decimal High { get; set; }

    /// <summary>
    /// [<c>2</c>] Low.
    /// </summary>
    [ArrayProperty(2)]
    public decimal Low { get; set; }

    /// <summary>
    /// [<c>3</c>] Contract volume.
    /// </summary>
    [ArrayProperty(3)]
    public decimal ContractVolume { get; set; }

    /// <summary>
    /// [<c>4</c>] Turnover.
    /// </summary>
    [ArrayProperty(4)]
    public decimal Turnover { get; set; }

    /// <summary>
    /// [<c>5</c>] Open.
    /// </summary>
    [ArrayProperty(5)]
    public decimal Open { get; set; }

    /// <summary>
    /// [<c>6</c>] Last price.
    /// </summary>
    [ArrayProperty(6)]
    public decimal LastPrice { get; set; }

    /// <summary>
    /// [<c>7</c>] Price change.
    /// </summary>
    [ArrayProperty(7)]
    public decimal PriceChange { get; set; }

    /// <summary>
    /// [<c>8</c>] Rolling percentage change.
    /// </summary>
    [ArrayProperty(8)]
    public decimal ChangePercent { get; set; }

    /// <summary>
    /// [<c>9</c>] Best bid.
    /// </summary>
    [ArrayProperty(9)]
    public decimal? BestBid { get; set; }

    /// <summary>
    /// [<c>10</c>] Best ask.
    /// </summary>
    [ArrayProperty(10)]
    public decimal? BestAsk { get; set; }

    /// <summary>
    /// [<c>11</c>] Contract code.
    /// </summary>
    [ArrayProperty(11)]
    public string ContractCode { get; set; } = string.Empty;

    /// <summary>
    /// [<c>12</c>] Cny price.
    /// </summary>
    [ArrayProperty(12)]
    public decimal? CnyPrice { get; set; }

    /// <summary>
    /// [<c>13</c>] Test flag.
    /// </summary>
    [ArrayProperty(13)]
    public int TestFlag { get; set; }

    /// <summary>
    /// [<c>14</c>] Additional value following the test flag in live messages.
    /// </summary>
    [ArrayProperty(14)]
    public decimal? AdditionalValue { get; set; }
}
