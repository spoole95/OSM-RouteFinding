using OverpassNet.Entities;

namespace OverpassNet.Routing;
public static class RouteFinder
{
    /// <summary>
    /// Find the shortest route between two nodes
    /// </summary>
    /// <returns>Every node along the route including the start and goal, or null when they are not connected</returns>
    public static List<Node>? AStar(Node start, Node goal, RoadNetwork network)
    {
        //Nodes to explore, lowest F score first. F is the distance from the start (G) plus the estimate to the goal (H)
        var openQueue = new PriorityQueue<Node, double>();
        var closedList = new HashSet<long>();

        // Dictionaries to hold g(n) and parent pointers
        var gScore = new Dictionary<long, double> { { start.Id, 0 } };
        var parentMap = new Dictionary<long, Node>();

        openQueue.Enqueue(start, Distance.Between(start, goal));

        //While there is nodes we can explore
        while (openQueue.TryDequeue(out var current, out _))
        {
            if (current.Id == goal.Id)
            {
                //We have reached the goal, reconstruct the path
                return ReconstructPath(parentMap, current);
            }

            if (!closedList.Add(current.Id))
            {
                //Already explored. A node is queued again each time a shorter way to it is found, as the queue can't
                //change the priority of an existing entry, so the longer ones are left behind
                continue;
            }

            var currentGScore = gScore[current.Id];

            foreach (var neighbour in network.Neighbours(current))
            {
                if (closedList.Contains(neighbour.Id))
                {
                    //We have already explored this node
                    continue;
                }

                // Tentative gScore (current gScore + distance to neighbor)
                double tentativeGScore = currentGScore + Distance.Between(current, neighbour);

                if (!gScore.TryGetValue(neighbour.Id, out var existingGScore) || tentativeGScore < existingGScore)
                {
                    gScore[neighbour.Id] = tentativeGScore;

                    // Set the current node as the parent of the neighbor
                    parentMap[neighbour.Id] = current;

                    openQueue.Enqueue(neighbour, tentativeGScore + Distance.Between(neighbour, goal));
                }
            }
        }

        return null; // No path found
    }

    private static List<Node> ReconstructPath(Dictionary<long, Node> parentMap, Node current)
    {
        var path = new List<Node> { current };

        while (parentMap.ContainsKey(current.Id))
        {
            current = parentMap[current.Id];
            path.Add(current);
        }

        path.Reverse();
        return path;
    }
}
