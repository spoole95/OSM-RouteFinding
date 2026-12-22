using OverpassNet.Query;
using Xunit.Abstractions;

namespace OverpassNet.Tests;

public class OverpassClientIntegrationTests
{
    private readonly ITestOutputHelper _outputHelper;
    public OverpassClientIntegrationTests(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }

    [Fact, Trait("Category", "Integration")]
    public async Task CanalsInArea_ShouldQuery()
    {
        var result = await new OverpassClient(new HttpClient()).GetAsync(new OverpassQueryBuilder()
            .Ways(way => way.WithTag("waterway", "canal").InAreaOfRelation(8485220))
            .IncludeMembers()
            .Output());

        _outputHelper.WriteLine($"{result.Elements.Count} elements returned");
        Assert.True(result.Elements?.Count > 0);
    }
}
