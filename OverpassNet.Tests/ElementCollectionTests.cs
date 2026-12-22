using OverpassNet.Entities;

namespace OverpassNet.Tests;

public class ElementCollectionTests
{
    [Fact]
    public void Bounds_ShouldSurroundEveryNode()
    {
        var result = new ElementCollection { Elements = [new Node(1) { Lat = 52, Lon = -1 }, new Node(2) { Lat = 51, Lon = 0.5 }, new Node(3) { Lat = 51.5, Lon = -2 }] };

        Assert.Equal(new BoundingBox(51, -2, 52, 0.5), result.Bounds);
    }

    [Fact]
    public void Bounds_NoNodes_ShouldBeNull()
    {
        Assert.Null(new ElementCollection().Bounds);
        Assert.Null(new ElementCollection { Elements = [new Way(1)] }.Bounds);
    }

    [Fact]
    public void Lookups_SameIdForEachType_ShouldBeSeparate()
    {
        var result = new ElementCollection { Elements = [new Node(1), new Way(1), new Relation(1), new Area(1), new Node(1)] };

        Assert.Single(result.Nodes);
        Assert.Single(result.Ways);
        Assert.Single(result.Relations);
        Assert.Single(result.Areas);
        Assert.Same(result.Nodes, result.Nodes);
    }
}
