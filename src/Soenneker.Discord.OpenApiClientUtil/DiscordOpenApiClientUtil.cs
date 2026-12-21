using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Discord.HttpClients.Abstract;
using Soenneker.Discord.OpenApiClientUtil.Abstract;
using Soenneker.Discord.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Discord.OpenApiClientUtil;

///<inheritdoc cref="IDiscordOpenApiClientUtil"/>
public sealed class DiscordOpenApiClientUtil : IDiscordOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<DiscordOpenApiClient> _client;

    public DiscordOpenApiClientUtil(IDiscordOpenApiHttpClient httpClientUtil, IConfiguration configuration)
    {
        _client = new AsyncSingleton<DiscordOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IDiscordOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new DiscordOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<DiscordOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
