using System.Collections.Generic;
using UnityEngine;

// A* search on a GridMap: finds the cheapest path between two cells
public static class AStar
{
    // 8 directions: straight and diagonal
    private static readonly Vector2Int[] Directions =
    {
        new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
        new(1, 1), new(1, -1), new(-1, 1), new(-1, -1)
    };
    private const float DiagonalCost = 1.41421356f;   // a diagonal step is √2 long

    // the cells from start to goal (both included); empty if there is no way
    public static List<Vector2Int> FindPath(GridMap grid, Vector2Int start, Vector2Int goal)
    {
        if (!grid.IsWalkable(start) || !grid.IsWalkable(goal)) return new List<Vector2Int>();

        var open = new List<Vector2Int> { start };                // cells waiting to be checked
        var closed = new HashSet<Vector2Int>();                   // cells already finished
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();  // how we reached each cell
        var costSoFar = new Dictionary<Vector2Int, float> { [start] = 0f };

        while (open.Count > 0)
        {
            // take the open cell with the lowest (cost so far + guess of what's left)
            int best = 0;
            float bestScore = costSoFar[open[0]] + Guess(open[0], goal);
            for (int i = 1; i < open.Count; i++)
            {
                float score = costSoFar[open[i]] + Guess(open[i], goal);
                if (score < bestScore) { bestScore = score; best = i; }
            }
            Vector2Int current = open[best];
            open.RemoveAt(best);

            if (current == goal) return Rebuild(cameFrom, current);
            closed.Add(current);

            foreach (Vector2Int dir in Directions)
            {
                Vector2Int next = current + dir;
                if (!grid.IsWalkable(next) || closed.Contains(next)) continue;

                bool diagonal = dir.x != 0 && dir.y != 0;
                // no cutting corners: a diagonal step needs both side cells free
                if (diagonal &&
                    (!grid.IsWalkable(new Vector2Int(current.x + dir.x, current.y)) ||
                     !grid.IsWalkable(new Vector2Int(current.x, current.y + dir.y))))
                    continue;

                float cost = costSoFar[current] + (diagonal ? DiagonalCost : 1f);
                if (costSoFar.TryGetValue(next, out float oldCost) && cost >= oldCost) continue;

                // found a cheaper way to reach "next"
                costSoFar[next] = cost;
                cameFrom[next] = current;
                if (!open.Contains(next)) open.Add(next);
            }
        }
        return new List<Vector2Int>();   // searched everything: no path
    }

    // the guess: the exact distance on an empty 8-direction grid, so A* still finds the shortest path
    private static float Guess(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return dx + dy + (DiagonalCost - 2f) * Mathf.Min(dx, dy);
    }

    // walk back from the goal through cameFrom, then flip the list
    private static List<Vector2Int> Rebuild(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int current)
    {
        var path = new List<Vector2Int> { current };
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
}