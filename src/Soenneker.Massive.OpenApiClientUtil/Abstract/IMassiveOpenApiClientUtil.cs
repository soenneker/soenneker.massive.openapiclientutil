using Soenneker.Massive.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Massive.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IMassiveOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Massive client.</summary>
    ValueTask<MassiveOpenApiClient> Get(CancellationToken cancellationToken = default);
}
