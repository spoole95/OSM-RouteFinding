using OverpassNet.Entities;

namespace OverpassNet.Routing.Tests;
public class ElementCollectionTests
{
    [Fact]
    public void Neighbours_ShouldReturnCorrectNeighbours()
    {
        // Arrange
        var node1 = new Node(1);
        var node2 = new Node(2);
        var node3 = new Node(3);
        var way1 = new Way(1) { Nodes = [ 1, 2 ] };
        var way2 = new Way(2) { Nodes = [ 2, 3 ] };

        ElementCollection map = new ElementCollection 
        { 
            Elements = new List<Element>
            {
                node1,
                node2,
                node3,
                way1,
                way2
            }
        };

        // Act
        var neighbours = map.Neighbours(node2);

        // Assert
        Assert.Equal(2, neighbours.Count);
        Assert.Contains(node1, neighbours);
        Assert.Contains(node3, neighbours);
    }

    [Fact]
    public void Neighbours_ClosedWay_ShouldLinkFirstAndLastNodes()
    {
        var nodes = Enumerable.Range(1, 4).Select(id => new Node(id)).ToArray();
        var roundabout = new Way(1) { Nodes = [1, 2, 3, 4, 1] };
        var map = new ElementCollection { Elements = [.. nodes, roundabout] };

        var neighbours = map.Neighbours(nodes[0]);

        Assert.Equal([2L, 4L], neighbours.Select(x => x.Id).Order());
    }

    [Fact]
    public void Neighbours_NodeWithEditor_ShouldBeFoundById()
    {
        var node1 = new Node(1) { UId = 77 };
        var node2 = new Node(2) { UId = 77 };
        var map = new ElementCollection { Elements = [node1, node2, new Way(1) { Nodes = [1, 2] }] };

        Assert.Equal([node2], map.Neighbours(node1));
    }

    [Fact]
    public void Neighbours_LinkedByTwoWays_ShouldBeReturnedOnce()
    {
        var node1 = new Node(1);
        var node2 = new Node(2);
        var map = new ElementCollection { Elements = [node1, node2, new Way(1) { Nodes = [1, 2] }, new Way(2) { Nodes = [2, 1] }] };

        Assert.Equal([node2], map.Neighbours(node1));
    }

    [Fact]
    public void Neighbours_NodeWithoutWay_ShouldBeEmpty()
    {
        var node = new Node(1);
        var map = new ElementCollection { Elements = [node] };

        Assert.Empty(map.Neighbours(node));
    }

    [Fact]
    public void Neighbours_NodeMissingFromMap_ShouldBeIgnored()
    {
        var node1 = new Node(1);
        var node3 = new Node(3);
        var map = new ElementCollection { Elements = [node1, node3, new Way(1) { Nodes = [1, 2, 3] }] };

        Assert.Empty(map.Neighbours(node1));
    }

    [Fact]
    public void Neighbours_CalledAgain_ShouldUseCache()
    {
        var node1 = new Node(1);
        var map = new ElementCollection { Elements = [node1, new Node(2), new Way(1) { Nodes = [1, 2] }] };

        Assert.Same(map.Neighbours(node1), map.Neighbours(node1));
    }

    [Fact]
    public void Neighbours_DifferentMaps_ShouldNotShareCache()
    {
        var node1 = new Node(1);
        var node2 = new Node(2);
        var node3 = new Node(3);
        var map1 = new ElementCollection { Elements = [node1, node2, new Way(1) { Nodes = [1, 2] }] };
        var map2 = new ElementCollection { Elements = [node1, node3, new Way(1) { Nodes = [1, 3] }] };

        Assert.Equal([node2], map1.Neighbours(node1));
        Assert.Equal([node3], map2.Neighbours(node1));
    }
}
