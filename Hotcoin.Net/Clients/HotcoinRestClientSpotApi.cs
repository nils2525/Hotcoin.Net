using CryptoExchange.Net.Objects;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Models;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Clients;

/// <inheritdoc />
internal sealed class HotcoinRestClientSpotApi(ILoggerFactory? logger, HttpClient? client, HotcoinRestOptions options)
    : HotcoinRestApi(logger, client, options.Environment.SpotRestAddress, options, options.SpotOptions), IHotcoinRestClientSpotApi
{
    private const string TickerPath = "/v1/market/ticker";

    /// <inheritdoc />
    public Task<HttpResult<HotcoinCurrency[]>> GetCurrenciesAsync(CancellationToken ct = default)
        => GetListAsync<HotcoinCurrency>(GetRequest("/v1/common/currencies", 1, 1), ct);

    /// <inheritdoc />
    public Task<HttpResult<HotcoinSymbol[]>> GetSymbolsAsync(CancellationToken ct = default)
        => GetListAsync<HotcoinSymbol>(GetRequest("/v1/common/symbols", 10, 1), ct);

    /// <inheritdoc />
    public Task<HttpResult<HotcoinTicker[]>> GetTickersAsync(CancellationToken ct = default)
        => GetListAsync<HotcoinTicker>(GetRequest(TickerPath, 10, 1), ct);

    /// <inheritdoc />
    public async Task<HttpResult<HotcoinTicker[]>> GetTickerAsync(string symbol, CancellationToken ct = default)
    {
        var parameters = new Parameters(new ParameterSerializationSettings()) { { "symbol", symbol } };
        var result = await SendAsync<HotcoinResponse<HotcoinResponse<HotcoinTicker>>>(GetRequest(TickerPath, 10, 1), parameters, ct).ConfigureAwait(false);
        if (!result.Success)
            return HttpResult.Fail<HotcoinTicker[]>(result);

        if (result.Data.Tickers is not [{ Tickers: { } rows }])
            return HttpResult.Fail<HotcoinTicker[]>(result, new DeserializeError("Missing Hotcoin single-market ticker array."));

        return HttpResult.Ok(result, rows);
    }
}
