using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Models;

/// <summary>
/// Common status fields for Hotcoin responses.
/// </summary>
internal abstract class HotcoinResponse
{
    /// <summary>
    /// [<c>code</c>] Numeric API status.
    /// </summary>
    [JsonPropertyName("code")]
    public int? Code { get; set; }

    /// <summary>
    /// [<c>msg</c>] Status description.
    /// </summary>
    [JsonPropertyName("msg")]
    public string? Message { get; set; }

    /// <summary>
    /// [<c>time</c>] Server time in milliseconds.
    /// </summary>
    [JsonPropertyName("time")]
    public long? Time { get; set; }

    /// <summary>
    /// [<c>status</c>] Ticker request status.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// [<c>timestamp</c>] Ticker response time in seconds.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long? Timestamp { get; set; }
}
