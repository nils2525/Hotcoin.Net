using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// An execution denominated in contracts. Hotcoin can send zero as the trade ID.
/// </summary>
[JsonConverter(typeof(ArrayConverter<HotcoinFill>))]
public sealed class HotcoinFill
{
    /// <summary>
    /// [<c>0</c>] Price.
    /// </summary>
    [ArrayProperty(0)]
    public decimal Price { get; set; }

    /// <summary>
    /// [<c>1</c>] Contracts.
    /// </summary>
    [ArrayProperty(1)]
    public decimal Contracts { get; set; }

    /// <summary>
    /// [<c>2</c>] Trade direction, long or short.
    /// </summary>
    [ArrayProperty(2)]
    public string Direction { get; set; } = string.Empty;

    /// <summary>
    /// [<c>3</c>] Timestamp milliseconds.
    /// </summary>
    [ArrayProperty(3)]
    public long TimestampMilliseconds { get; set; }

    /// <summary>
    /// [<c>4</c>] Trade id.
    /// </summary>
    [ArrayProperty(4)]
    public long TradeId { get; set; }
}
