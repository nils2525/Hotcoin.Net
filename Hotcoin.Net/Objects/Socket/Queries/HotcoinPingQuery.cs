using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Hotcoin.Net.Objects.Socket.Queries;

/// <summary>
/// Keeps the futures connection active. See https://www.hotcoin.com/en_US/docs/?navId=2#ping.
/// </summary>
internal sealed class HotcoinPingQuery : Query<string>
{
    /// <summary>
    /// Requires a pong before the next heartbeat.
    /// </summary>
    internal HotcoinPingQuery() : base(new Dictionary<string, string> { ["event"] = "ping" }, false, 0)
    {
        RequestTimeout = TimeSpan.FromSeconds(10);
        MessageRouter = MessageRouter.CreateVoid<string>("pong");
    }
}
