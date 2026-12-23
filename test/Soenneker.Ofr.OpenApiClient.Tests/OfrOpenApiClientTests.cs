using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Ofr.OpenApiClient.Tests;

public sealed class OfrOpenApiClientTests
{
    [Test]
    public async Task SetsDefaultServerAndPreservesOverrides()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        _ = new OfrOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl.TrimEnd('/')).IsEqualTo("https://data.financialresearch.gov/v1");
        adapter.BaseUrl = "https://example.org";
        _ = new OfrOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl).IsEqualTo("https://example.org");
    }
}
