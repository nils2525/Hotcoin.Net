using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects.Options;
using CryptoExchange.Net.SharedApis;
using Hotcoin.Net.Clients.MessageHandlers;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;

namespace Hotcoin.Net.Clients;

/// <summary>
/// Shares socket serialization and the verified connection size between Hotcoin markets.
/// </summary>
internal abstract class HotcoinSocketApi : SocketApiClient<HotcoinEnvironment, HMACCredential>
{
    /// <summary>
    /// Configures the public connection for one market.
    /// </summary>
    protected HotcoinSocketApi(ILoggerFactory? logger, string address, HotcoinSocketOptions options, SocketApiOptions apiOptions)
        : base(logger, HotcoinExchange.ExchangeName, address, options, apiOptions)
        => MaxIndividualSubscriptionsPerConnection = HotcoinExchange.SubscriptionsPerConnection;

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(HotcoinExchange.Serializer);

    /// <inheritdoc />
    public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new HotcoinSocketMessageHandler();

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => HotcoinExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode);
}
