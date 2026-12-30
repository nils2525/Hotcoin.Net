using CryptoExchange.Net.Objects;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Models;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;

namespace Hotcoin.Net.Clients;

/// <inheritdoc />
internal sealed class HotcoinRestClientFuturesApi(ILoggerFactory? logger, HttpClient? client, HotcoinRestOptions options)
    : HotcoinRestApi(logger, client, options.Environment.FuturesRestAddress, options, options.FuturesOptions), IHotcoinRestClientFuturesApi
{
    /// <inheritdoc />
    public Task<HttpResult<HotcoinContract[]>> GetContractsAsync(CancellationToken ct = default)
        => GetListAsync<HotcoinContract>(GetRequest("/api/v1/perpetual/public", 10, 2), ct);

    /// <inheritdoc />
    public Task<HttpResult<HotcoinContractTicker[]>> GetTickersAsync(CancellationToken ct = default)
        => GetListAsync<HotcoinContractTicker>(GetRequest("/api/v1/perpetual/public/contracts", 10, 2), ct);
}
