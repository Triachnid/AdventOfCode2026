namespace AdventOfCode2026;

internal static class Day6
{
    public static async Task Execute1Async()
    {
        var nodes = await ReadInputAsync();

        var centerNode = default(int?);
        var bestEccentricity = int.MaxValue;

        foreach (var node in nodes.Keys)
        {
            var eccentricity = GetMaxShortestDistance(node);
            if(eccentricity < bestEccentricity)
            {
                bestEccentricity = eccentricity;
                centerNode = node;
            }
        }

        Console.WriteLine(centerNode);

        int GetMaxShortestDistance(int startingNode)
        {
            var distance = new Dictionary<int,int> { [startingNode] = 0 };
            var queue = new Queue<int>();
            int maxDistance = 0;

            queue.Enqueue(startingNode);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                //order.Add(node);
                var currentDistance = distance[node];

                if(currentDistance > maxDistance)
                {
                    maxDistance = currentDistance;
                }

                if(nodes.TryGetValue(node, out var connections))
                {
                    foreach (var connection in connections)
                    {
                        if (!distance.ContainsKey(connection))
                        {
                            distance[connection] = currentDistance + 1;
                            queue.Enqueue(connection);
                        }
                    }
                }
            }

            return maxDistance;
        }
    }

    private static async Task<Dictionary<int, List<int>>> ReadInputAsync()
    {
        var nodes = new Dictionary<int,List<int>>();
        var input = await File.ReadAllLinesAsync("input/day6");
        foreach(var line in input)
        {
            var parts = line.Split('-');
            var key = int.Parse(parts[0]);
            var connections = parts[1].Split(',').Select(x => int.Parse(x));
            AddOrUpdateNode(key, connections);
            foreach(var connection in connections)
            {
                AddOrUpdateNode(connection, [key]);
            }
        }
        return nodes;

        void AddOrUpdateNode(int key, params IEnumerable<int> connections)
        {
            if(nodes.TryGetValue(key, out var x))
            {
               x.AddRange(connections); 
            }
            else
            {
                nodes.Add(key, [..connections]);
            }
        }
    }

    public static async Task Execute2Async()
    {
        var nodes = await ReadInputAsync();
        var corners = nodes
            .Where(node => node.Value.Count == 2)
            .Select(node => node.Key)
            .ToArray();

        if (corners.Length != 4)
        {
            throw new InvalidOperationException($"Expected 4 grid corners, found {corners.Length}.");
        }

        var distancesFromFirstCorner = GetDistances(nodes, corners[0]);
        var adjacentCorner = corners
            .Where(corner => corner != corners[0])
            .Select(corner => (Node: corner, Distance: distancesFromFirstCorner[corner]))
            .MinBy(corner => corner.Distance);
        var sideLength = adjacentCorner.Distance;
        var distancesFromAdjacentCorner = GetDistances(nodes, adjacentCorner.Node);
        var positions = new Dictionary<int, Coordinate>();

        foreach (var node in nodes.Keys)
        {
            var distanceFromFirst = distancesFromFirstCorner[node];
            var distanceFromAdjacent = distancesFromAdjacentCorner[node];
            var xNumerator = distanceFromFirst - distanceFromAdjacent + sideLength;
            var yNumerator = distanceFromFirst + distanceFromAdjacent - sideLength;

            if (xNumerator % 2 != 0 || yNumerator % 2 != 0)
            {
                throw new InvalidOperationException($"Node {node} does not lie on the expected square grid.");
            }

            var position = new Coordinate(xNumerator / 2, yNumerator / 2);
            if (position.X < 0 || position.X > sideLength || position.Y < 0 || position.Y > sideLength)
            {
                throw new InvalidOperationException($"Node {node} lies outside the expected square grid.");
            }

            positions.Add(node, position);
        }

        var anchorCoordinates = new Dictionary<int, Coordinate>
        {
            [1] = new(47, 30),
            [2] = new(29, 59),
            [3] = new(56, 35)
        };
        var matchingCoordinates = new List<Coordinate>();

        foreach (var swapAxes in new[] { false, true })
        {
            foreach (var xSign in new[] { -1, 1 })
            {
                foreach (var ySign in new[] { -1, 1 })
                {
                    var transformedAnchor1 = Transform(positions[1], swapAxes, xSign, ySign);
                    var offset = new Coordinate(
                        anchorCoordinates[1].X - transformedAnchor1.X,
                        anchorCoordinates[1].Y - transformedAnchor1.Y);

                    if (anchorCoordinates.All(anchor =>
                    {
                        var transformed = Transform(positions[anchor.Key], swapAxes, xSign, ySign);
                        return transformed.X + offset.X == anchor.Value.X
                            && transformed.Y + offset.Y == anchor.Value.Y;
                    }))
                    {
                        var transformedTarget = Transform(positions[2026], swapAxes, xSign, ySign);
                        matchingCoordinates.Add(new(
                            transformedTarget.X + offset.X,
                            transformedTarget.Y + offset.Y));
                    }
                }
            }
        }

        if (matchingCoordinates.Count != 1)
        {
            throw new InvalidOperationException(
                $"Expected exactly one orientation matching the anchor lights, found {matchingCoordinates.Count}.");
        }

        var target = matchingCoordinates[0];
        Console.WriteLine($"{target.X},{target.Y}");
    }

    private static Dictionary<int, int> GetDistances(
        Dictionary<int, List<int>> nodes,
        int startingNode)
    {
        var distances = new Dictionary<int, int> { [startingNode] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(startingNode);

        while (queue.TryDequeue(out var node))
        {
            foreach (var connection in nodes[node])
            {
                if (!distances.ContainsKey(connection))
                {
                    distances[connection] = distances[node] + 1;
                    queue.Enqueue(connection);
                }
            }
        }

        return distances;
    }

    private static Coordinate Transform(Coordinate position, bool swapAxes, int xSign, int ySign)
        => swapAxes
            ? new(position.Y * xSign, position.X * ySign)
            : new(position.X * xSign, position.Y * ySign);

    private readonly record struct Coordinate(int X, int Y);
}
