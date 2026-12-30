using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using Hotcoin.Net.Objects.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Hotcoin.Net.Clients.MessageHandlers;

/// <summary>
/// Preserves HTTP and application errors, including errors inside a single-pair ticker response.
/// </summary>
internal sealed class HotcoinRestMessageHandler : JsonRestMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options => HotcoinExchange.Serializer;

    /// <inheritdoc />
    public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders responseHeaders, Stream responseStream)
    {
        var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
        if (error != null)
            return error;

        using var body = document!;
        var root = body.RootElement;
        var code = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("code", out var value) ? value.ToString() : httpStatusCode.ToString();
        var message = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("msg", out value) ? value.ToString() : root.ToString();
        return new ServerError(code, ErrorInfo.Unknown with { Message = message });
    }

    /// <inheritdoc />
    public override Error? CheckDeserializedResponse<T>(HttpResponseHeaders responseHeaders, T result)
    {
        if (result is not HotcoinResponse response)
            return null;

        if (response is HotcoinResponse<HotcoinResponse<HotcoinTicker>> single && single.Status == "ok" && single.Tickers is [var inner])
            response = inner;

        if (response.Code == 200 || response.Status == "ok")
            return null;

        var code = response.Code?.ToString() ?? response.Status ?? "unknown";
        return new ServerError(code, ErrorInfo.Unknown with { Message = response.Message ?? code });
    }
}
