using CryptoExchange.Net;
using Hotcoin.Net.Clients;
using Hotcoin.Net.Interfaces.Clients;
using Hotcoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers native Hotcoin clients.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the public HTTP and WebSocket clients with the configured environment and proxy.
    /// </summary>
    public static IServiceCollection AddHotcoin(this IServiceCollection services, Action<HotcoinOptions>? configure = null)
    {
        var options = new HotcoinOptions();
        configure?.Invoke(options);
        options.Rest.Environment = options.Environment ?? options.Rest.Environment;
        options.Socket.Environment = options.Environment ?? options.Socket.Environment;
        options.Rest.ApiCredentials = options.ApiCredentials ?? options.Rest.ApiCredentials;
        options.Socket.ApiCredentials = options.ApiCredentials ?? options.Socket.ApiCredentials;
        services.AddSingleton(Options.Options.Create(options));
        services.AddSingleton(Options.Options.Create(options.Rest));
        services.AddSingleton(Options.Options.Create(options.Socket));
        services.AddHttpClient<IHotcoinRestClient, HotcoinRestClient>((client, provider) =>
        {
            var rest = provider.GetRequiredService<IOptions<HotcoinRestOptions>>();
            client.Timeout = rest.Value.RequestTimeout;
            return new HotcoinRestClient(client, provider.GetRequiredService<ILoggerFactory>(), rest);
        }).ConfigurePrimaryHttpMessageHandler(provider => LibraryHelpers.CreateHttpClientMessageHandler(
            provider.GetRequiredService<IOptions<HotcoinRestOptions>>().Value)).SetHandlerLifetime(Timeout.InfiniteTimeSpan);
        services.Add(new ServiceDescriptor(typeof(IHotcoinSocketClient), typeof(HotcoinSocketClient),
            options.SocketClientLifeTime ?? ServiceLifetime.Singleton));
        services.AddSingleton(provider => new HotcoinUserClientProvider(
            provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(IHotcoinRestClient)),
            provider.GetRequiredService<ILoggerFactory>(),
            provider.GetRequiredService<IOptions<HotcoinRestOptions>>(),
            provider.GetRequiredService<IOptions<HotcoinSocketOptions>>()));
        return services;
    }
}
