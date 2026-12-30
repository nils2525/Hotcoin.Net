using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using System.Text.Json;

namespace Hotcoin.Net.Objects.Socket.Queries;

/// <summary>
/// Correlates a subscription by its channel because the server does not echo request identifiers.
/// </summary>
internal sealed class HotcoinQuery : Query<HotcoinAcknowledgement>
{
    /// <summary>
    /// Expects a single acknowledgement for the requested topic.
    /// </summary>
    internal HotcoinQuery(object request, string identifier) : base(request, false)
        => MessageRouter = MessageRouter.CreateForQuery<HotcoinAcknowledgement>(identifier, Handle);

    private static CallResult<HotcoinAcknowledgement> Handle(SocketConnection connection, DateTime receiveTime, string? originalData, HotcoinAcknowledgement response)
    {
        if (response.Code == 200 || response.Data.ValueKind == JsonValueKind.Object
            && response.Data.TryGetProperty("result", out var result) && result.ValueKind == JsonValueKind.True)
            return CallResult<HotcoinAcknowledgement>.Ok(response, originalData);

        var error = ErrorInfo.Unknown with { Message = response.Message ?? "Hotcoin rejected the subscription request." };
        return CallResult<HotcoinAcknowledgement>.Fail(new ServerError(response.Code?.ToString() ?? "false", error), originalData);
    }
}
