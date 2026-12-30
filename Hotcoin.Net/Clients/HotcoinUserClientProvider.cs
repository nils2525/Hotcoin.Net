using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Hotcoin.Net.Clients;

/// <summary>
/// Maintains independently configured Hotcoin clients by caller.
/// </summary>
public sealed class HotcoinUserClientProvider(HttpClient httpClient, ILoggerFactory loggerFactory,
    IOptions<HotcoinRestOptions> restOptions, IOptions<HotcoinSocketOptions> socketOptions)
    : UserClientProvider<IHotcoinRestClient, IHotcoinSocketClient, HotcoinRestOptions, HotcoinSocketOptions, HMACCredential, HotcoinEnvironment>(
        httpClient, loggerFactory, restOptions, socketOptions)
{
    /// <inheritdoc />
    public override string ExchangeName => HotcoinExchange.ExchangeName;

    /// <inheritdoc />
    protected override IHotcoinRestClient ConstructRestClient(HttpClient client, ILoggerFactory? loggerFactory, IOptions<HotcoinRestOptions> options)
        => new HotcoinRestClient(client, loggerFactory, options);

    /// <inheritdoc />
    protected override IHotcoinSocketClient ConstructSocketClient(ILoggerFactory? loggerFactory, IOptions<HotcoinSocketOptions> options)
        => new HotcoinSocketClient(options, loggerFactory);
}
