using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Options;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.SharedApis;
using Hotcoin.Net.Clients.MessageHandlers;
using Hotcoin.Net.Objects.Models;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Clients;

/// <summary>
/// Sends unauthenticated market data requests using shared per-operation request budgets.
/// </summary>
internal abstract class HotcoinRestApi(ILoggerFactory? logger, HttpClient? client, string address, HotcoinRestOptions options, RestApiOptions apiOptions)
    : RestApiClient<HotcoinEnvironment, HMACCredential>(logger, HotcoinExchange.ExchangeName, client, address, options, apiOptions)
{
    private static readonly RequestDefinitionCache Definitions = new();

    /// <inheritdoc />
    protected override IRestMessageHandler MessageHandler { get; } = new HotcoinRestMessageHandler();

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(HotcoinExchange.Serializer);

    /// <summary>
    /// Defines one request per unit of the operation's call allowance.
    /// </summary>
    protected RequestDefinition GetRequest(string path, int calls, int seconds)
        => Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, path, HotcoinExchange.RateLimiter,
            limitGuard: new SingleLimitGuard(calls, TimeSpan.FromSeconds(seconds), RateLimitWindowType.Sliding));

    /// <summary>
    /// Reads a complete non-paginated catalogue.
    /// </summary>
    protected async Task<HttpResult<T[]>> GetListAsync<T>(RequestDefinition request, CancellationToken ct)
    {
        var result = await SendAsync<HotcoinResponse<T>>(request, null, ct).ConfigureAwait(false);
        if (!result.Success)
            return HttpResult.Fail<T[]>(result);

        var rows = result.Data.Data ?? result.Data.Tickers;
        return rows == null
            ? HttpResult.Fail<T[]>(result, new DeserializeError("Missing Hotcoin catalogue or ticker array."))
            : HttpResult.Ok(result, rows);
    }

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => HotcoinExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode);
}
