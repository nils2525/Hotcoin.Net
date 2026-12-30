using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Objects.Options;

namespace Hotcoin.Net.Objects.Options;

/// <summary>
/// Configures the Hotcoin clients together.
/// </summary>
public sealed class HotcoinOptions : LibraryOptions<HotcoinRestOptions, HotcoinSocketOptions, HMACCredential, HotcoinEnvironment>
{
}
