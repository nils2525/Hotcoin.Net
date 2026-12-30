using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hotcoin.Net.Objects.Socket;

/// <summary>
/// Spot reports success by code. Futures reports it in data.result.
/// </summary>
internal sealed class HotcoinAcknowledgement
{
    /// <summary>
    /// [<c>code</c>] Spot result code.
    /// </summary>
    [JsonPropertyName("code")]
    public int? Code { get; set; }

    /// <summary>
    /// [<c>msg</c>] Spot status message.
    /// </summary>
    [JsonPropertyName("msg")]
    public string? Message { get; set; }

    /// <summary>
    /// [<c>data</c>] Futures result object.
    /// </summary>
    [JsonPropertyName("data")]
    public JsonElement Data { get; set; }
}
