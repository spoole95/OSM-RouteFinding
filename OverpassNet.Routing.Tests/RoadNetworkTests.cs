using OverpassNet.Entities;
using System.Net;

namespace OverpassNet.Routing.Tests;
public class RoadNetworkTests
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
        var neighbours = new RoadNetwork(map).Neighbours(node2);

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

        var neighbours = new RoadNetwork(map).Neighbours(nodes[0]);

        Assert.Equal([2L, 4L], neighbours.Select(x => x.Id).Order());
    }

    [Fact]
    public void Neighbours_NodeWithEditor_ShouldBeFoundById()
    {
        var node1 = new Node(1) { UId = 77 };
        var node2 = new Node(2) { UId = 77 };
        var map = new ElementCollection { Elements = [node1, node2, new Way(1) { Nodes = [1, 2] }] };

        Assert.Equal([node2], new RoadNetwork(map).Neighbours(node1));
    }

    [Fact]
    public void Neighbours_LinkedByTwoWays_ShouldBeReturnedOnce()
    {
        var node1 = new Node(1);
        var node2 = new Node(2);
        var map = new ElementCollection { Elements = [node1, node2, new Way(1) { Nodes = [1, 2] }, new Way(2) { Nodes = [2, 1] }] };

        Assert.Equal([node2], new RoadNetwork(map).Neighbours(node1));
    }

    [Fact]
    public void Neighbours_NodeWithoutWay_ShouldBeEmpty()
    {
        var node = new Node(1);
        var map = new ElementCollection { Elements = [node] };

        Assert.Empty(new RoadNetwork(map).Neighbours(node));
    }

    [Fact]
    public void Neighbours_NodeMissingFromMap_ShouldBeIgnored()
    {
        var node1 = new Node(1);
        var node3 = new Node(3);
        var map = new ElementCollection { Elements = [node1, node3, new Way(1) { Nodes = [1, 2, 3] }] };

        Assert.Empty(new RoadNetwork(map).Neighbours(node1));
    }

    [Fact]
    public async Task LoadAsync_ShouldQueryForWaysWithTheirNodes()
    {
        var server = new FakeServer("""{"elements":[{"type":"way","id":1,"nodes":[1,2]},{"type":"node","id":1,"lat":1,"lon":2},{"type":"node","id":2,"lat":1,"lon":3}]}""");

        var network = await RoadNetwork.LoadAsync(new OverpassClient(new HttpClient(server)), new BoundingBox(1, 2, 3, 4));

        Assert.Equal([2L], network.Neighbours(network.Nodes[1]).Select(x => x.Id));
        Assert.Contains("""way["highway"](1,2,3,4);""", server.Query);
    }

    private class FakeServer(string response) : HttpMessageHandler
    {
        public string? Query { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Query = WebUtility.UrlDecode(await request.Content!.ReadAsStringAsync(cancellationToken));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(response, System.Text.Encoding.UTF8, "application/json") };
        }
    }
}
