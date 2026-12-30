using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Hotcoin.Net.Clients;

/// <inheritdoc />
public sealed class HotcoinRestClient : BaseRestClient<HotcoinEnvironment, HMACCredential>, IHotcoinRestClient
{
    /// <inheritdoc />
    public IHotcoinRestClientSpotApi SpotApi { get; }

    /// <inheritdoc />
    public IHotcoinRestClientFuturesApi FuturesApi { get; }

    /// <summary>
    /// Creates both public market clients.
    /// </summary>
    public HotcoinRestClient(HttpClient? httpClient, ILoggerFactory? loggerFactory, IOptions<HotcoinRestOptions> options)
        : base(loggerFactory, HotcoinExchange.ExchangeName)
    {
        Initialize(options.Value);
        SpotApi = AddApiClient(new HotcoinRestClientSpotApi(loggerFactory, httpClient, options.Value));
        FuturesApi = AddApiClient(new HotcoinRestClientFuturesApi(loggerFactory, httpClient, options.Value));
    }
}
