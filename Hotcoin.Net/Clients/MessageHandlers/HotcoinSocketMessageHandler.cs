using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using System.Net.WebSockets;
using System.Text.Json;

namespace Hotcoin.Net.Clients.MessageHandlers;

/// <summary>
/// Identifies the top-level channel without materializing a second copy of the ticker array.
/// </summary>
internal sealed class HotcoinSocketMessageHandler : ISocketMessageHandler
{
    /// <inheritdoc />
    public string? GetTypeIdentifier(ReadOnlySpan<byte> data, WebSocketMessageType? webSocketMessageType)
    {
        var reader = new Utf8JsonReader(data);
        string? spotTopic = null;
        string? channel = null;
        string? type = null;
        string? contract = null;
        var hasData = false;
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals("ping"u8))
                return "ping";
            if (reader.ValueTextEquals("event"u8))
            {
                reader.Read();
                return reader.GetString();
            }

            if (reader.ValueTextEquals("ch"u8))
            {
                reader.Read();
                spotTopic = reader.GetString();
            }
            else if (reader.ValueTextEquals("channel"u8))
            {
                reader.Read();
                channel = reader.GetString();
            }
            else if (reader.ValueTextEquals("type"u8))
            {
                reader.Read();
                type = reader.GetString();
            }
            else if (reader.ValueTextEquals("contractCode"u8))
            {
                reader.Read();
                contract = reader.GetString();
            }
            else
            {
                hasData |= reader.ValueTextEquals("data"u8);
                reader.Skip();
            }
        }

        if (spotTopic != null)
            return hasData ? spotTopic : "ack:" + spotTopic;
        if (type != null)
            return channel == "unsubscribe" ? channel + type : channel + type + contract;
        return hasData ? null : "welcome";
    }

    /// <inheritdoc />
    public string? GetTopicFilter(object deserializedObject) => null;

    /// <inheritdoc />
    public object Deserialize(ReadOnlySpan<byte> data, Type type)
        => JsonSerializer.Deserialize(data, HotcoinExchange.Serializer.GetTypeInfo(type))!;
}
