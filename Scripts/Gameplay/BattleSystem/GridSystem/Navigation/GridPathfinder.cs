using System.Collections.Generic;
using UnityEngine;

public class GridPathfinder
{
    private static readonly Vector2Int[] CardinalDirs =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public static int ManhattanDistance(Vector2Int a, Vector2Int b)
        => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

    public bool IsStraightPathClear(IReadOnlyDictionary<Vector2Int, GridCell> grid, Vector2Int start, Vector2Int end)
    {
        Vector2Int current = start;
        while (current != end)
        {
            if (current.x != end.x) current.x += end.x > current.x ? 1 : -1;
            else if (current.y != end.y) current.y += end.y > current.y ? 1 : -1;

            if (current != end && grid.TryGetValue(current, out GridCell cell))
            {
                if (!cell.IsWalkable || cell.OccupiedCard != null) return false;
            }
        }
        return true;
    }

    public Dictionary<Vector2Int, int> ComputeReachableDistances(
        IReadOnlyDictionary<Vector2Int, GridCell> grid, Vector2Int origin, int maxRange, int movementPoints)
    {
        var distances = new Dictionary<Vector2Int, int>();
        if (movementPoints <= 0) return distances;

        var queue = new Queue<Vector2Int>();
        queue.Enqueue(origin);
        distances[origin] = 0;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            int dist = distances[current];
            if (dist >= maxRange) continue;

            foreach (var dir in CardinalDirs)
            {
                Vector2Int next = current + dir;
                if (!grid.TryGetValue(next, out GridCell cell)) continue;
                if (!cell.IsWalkable || cell.OccupiedCard != null || distances.ContainsKey(next)) continue;

                distances[next] = dist + 1;
                queue.Enqueue(next);
            }
        }
        return distances;
    }

    public List<GridCell> FindPath(IReadOnlyDictionary<Vector2Int, GridCell> grid, Vector2Int start, Vector2Int end)
    {
        var result = new List<GridCell>();
        if (!grid.TryGetValue(start, out GridCell startCell) || !grid.TryGetValue(end, out GridCell endCell))
            return result;

        foreach (var cell in grid.Values) cell.ParentNode = null;

        var queue = new Queue<GridCell>();
        var visited = new HashSet<GridCell>();
        queue.Enqueue(startCell);
        visited.Add(startCell);

        bool found = false;
        while (queue.Count > 0)
        {
            GridCell current = queue.Dequeue();
            if (current == endCell) { found = true; break; }

            foreach (var dir in CardinalDirs)
            {
                if (!grid.TryGetValue(current.GridPosition + dir, out GridCell neighbor)) continue;
                if (visited.Contains(neighbor) || !neighbor.IsWalkable || neighbor.OccupiedCard != null || !neighbor.IsWalkableRange)
                    continue;

                neighbor.ParentNode = current;
                visited.Add(neighbor);
                queue.Enqueue(neighbor);
            }
        }

        if (!found) return result;

        for (GridCell curr = endCell; curr != null; curr = curr.ParentNode)
            result.Add(curr);

        result.Reverse();
        return result;
    }
}
