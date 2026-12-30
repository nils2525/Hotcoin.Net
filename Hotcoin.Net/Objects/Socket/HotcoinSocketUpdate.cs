using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Socket;

/// <summary>
/// Push envelope for either market. Spot sends ts and futures sends timestamp.
/// </summary>
internal sealed class HotcoinSocketUpdate<T>
{
    /// <summary>
    /// [<c>data</c>] Native update.
    /// </summary>
    [JsonPropertyName("data")]
    public required T Data { get; set; }

    /// <summary>
    /// [<c>ts</c>] Spot server timestamp.
    /// </summary>
    [JsonPropertyName("ts")]
    public DateTime? SpotTimestamp { get; set; }

    /// <summary>
    /// [<c>timestamp</c>] Perpetual server timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime? FuturesTimestamp { get; set; }
}
