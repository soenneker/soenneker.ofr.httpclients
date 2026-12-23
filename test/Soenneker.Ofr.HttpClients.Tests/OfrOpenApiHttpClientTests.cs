using Soenneker.Ofr.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Ofr.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class OfrOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IOfrOpenApiHttpClient _httpclient;

    public OfrOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IOfrOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://data.financialresearch.gov/v1");
    }
}


