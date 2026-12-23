using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Ofr.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Ofr.
/// </summary>
public interface IOfrOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for Ofr requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


