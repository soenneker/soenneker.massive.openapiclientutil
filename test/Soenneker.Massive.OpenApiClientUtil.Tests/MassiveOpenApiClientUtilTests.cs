using Soenneker.Massive.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Massive.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class MassiveOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IMassiveOpenApiClientUtil _openapiclientutil;

    public MassiveOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IMassiveOpenApiClientUtil>(true);
    }

    [Test]
    public void Default()
    {

    }
}
