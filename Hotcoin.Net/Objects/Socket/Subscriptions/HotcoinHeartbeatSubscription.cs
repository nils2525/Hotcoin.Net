using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Objects.Socket.Subscriptions;

/// <summary>
/// Answers server-initiated spot heartbeats. See https://www.hotcoin.com/en_US/docs/?navId=1#access-instructions-3.
/// </summary>
internal sealed class HotcoinHeartbeatSubscription : SystemSubscription
{
    private static readonly Dictionary<string, string> Pong = new() { ["pong"] = "pong" };

    /// <summary>
    /// Registers the welcome and ping messages on each connection.
    /// </summary>
    internal HotcoinHeartbeatSubscription(ILogger logger) : base(logger)
        => MessageRouter = MessageRouter.CreateForEvent<string>(["welcome", "ping"], Handle);

    private static CallResult Handle(SocketConnection connection, DateTime receiveTime, string? originalData, string message)
    {
        if (connection.Status == SocketStatus.Connected && connection.Connected && message.Contains("\"ping\"", StringComparison.Ordinal))
            _ = connection.SendAsync(ExchangeHelpers.NextId(), Pong, 0);
        return CallResult.Ok();
    }
}
