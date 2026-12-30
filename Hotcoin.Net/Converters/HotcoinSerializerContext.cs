using Hotcoin.Net.Objects.Models;
using Hotcoin.Net.Objects.Socket;
using System.Text.Json.Serialization;

namespace Hotcoin.Net.Converters;

/// <summary>
/// Metadata for native public market requests and responses.
/// </summary>
[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(HotcoinResponse<HotcoinCurrency>))]
[JsonSerializable(typeof(HotcoinResponse<HotcoinSymbol>))]
[JsonSerializable(typeof(HotcoinResponse<HotcoinTicker>))]
[JsonSerializable(typeof(HotcoinResponse<HotcoinResponse<HotcoinTicker>>))]
[JsonSerializable(typeof(HotcoinResponse<HotcoinContract>))]
[JsonSerializable(typeof(HotcoinResponse<HotcoinContractTicker>))]
[JsonSerializable(typeof(HotcoinSocketUpdate<HotcoinBookTicker>))]
[JsonSerializable(typeof(HotcoinSocketUpdate<HotcoinTickerUpdate>))]
[JsonSerializable(typeof(HotcoinSocketUpdate<HotcoinTrade[]>))]
[JsonSerializable(typeof(HotcoinSocketUpdate<HotcoinFuturesTickerUpdate[]>))]
[JsonSerializable(typeof(HotcoinSocketUpdate<HotcoinFill[]>))]
[JsonSerializable(typeof(HotcoinAcknowledgement))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[JsonSerializable(typeof(Dictionary<string, string>))]
internal partial class HotcoinSerializerContext : JsonSerializerContext
{
}
