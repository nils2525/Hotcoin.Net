using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Public REST envelope. Single spot ticker queries return an extra ticker envelope.
/// </summary>
internal sealed class HotcoinResponse<T> : HotcoinResponse
{
    /// <summary>
    /// [<c>data</c>] Catalogue rows.
    /// </summary>
    [JsonPropertyName("data")]
    public T[]? Data { get; set; }

    /// <summary>
    /// [<c>ticker</c>] Ticker rows or nested single-pair responses.
    /// </summary>
    [JsonPropertyName("ticker")]
    public T[]? Tickers { get; set; }
}
