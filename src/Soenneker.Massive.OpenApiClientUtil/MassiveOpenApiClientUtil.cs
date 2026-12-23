using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Massive.HttpClients.Abstract;
using Soenneker.Massive.OpenApiClientUtil.Abstract;
using Soenneker.Massive.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Massive.OpenApiClientUtil;

public sealed class MassiveOpenApiClientUtil : IMassiveOpenApiClientUtil
{
    private readonly AsyncSingleton<MassiveOpenApiClient> _client;

    public MassiveOpenApiClientUtil(IMassiveOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<MassiveOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new MassiveOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<MassiveOpenApiClient> Get(CancellationToken cancellationToken = default)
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
