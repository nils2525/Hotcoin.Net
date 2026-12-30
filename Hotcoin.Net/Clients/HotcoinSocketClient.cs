using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Hotcoin.Net.Clients;

/// <inheritdoc />
public sealed class HotcoinSocketClient : BaseSocketClient<HotcoinEnvironment, HMACCredential>, IHotcoinSocketClient
{
    /// <inheritdoc />
    public IHotcoinSocketClientSpotApi SpotApi { get; }

    /// <inheritdoc />
    public IHotcoinSocketClientFuturesApi FuturesApi { get; }

    /// <summary>
    /// Creates both public market clients.
    /// </summary>
    public HotcoinSocketClient(IOptions<HotcoinSocketOptions> options, ILoggerFactory? loggerFactory = null)
        : base(loggerFactory, HotcoinExchange.ExchangeName)
    {
        Initialize(options.Value);
        SpotApi = AddApiClient(new HotcoinSocketClientSpotApi(loggerFactory, options.Value));
        FuturesApi = AddApiClient(new HotcoinSocketClientFuturesApi(loggerFactory, options.Value));
    }
}
