using System.Collections.Generic;
using UnityEngine;

// builds the walkable grid from the floor shape and the obstacles,
// and answers "which points does the dog walk through from A to B"
public class FloorGrid : MonoBehaviour
{
    [SerializeField] private Collider2D floor;           // the walkable floor shape
    [SerializeField] private LayerMask obstacleLayers;   // furniture and walls to walk around
    [SerializeField] private float cellSize = 0.25f;     // world units per cell
    [SerializeField] private float clearance = 0.15f;    // how far the dog keeps from obstacles
    [SerializeField] private bool drawGrid = true;       // show the cells in the Scene view

    private GridMap grid;
    private Vector2 origin;                              // world corner of cell (0,0)
    private List<Vector2> lastPath = new();              // drawn in yellow, for checking

    void Awake() => Build();

    // right-click the component header -> "Rebuild grid" after moving obstacles
    [ContextMenu("Rebuild grid")]
    public void Build()
    {
        Bounds bounds = floor.bounds;
        origin = bounds.min;
        int width = Mathf.CeilToInt(bounds.size.x / cellSize);
        int height = Mathf.CeilToInt(bounds.size.y / cellSize);
        grid = new GridMap(width, height);

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = new(x, y);
                Vector2 point = CellToWorld(cell);
                bool onFloor = floor.OverlapPoint(point);
                bool blocked = Physics2D.OverlapCircle(point, clearance, obstacleLayers) != null;
                grid.SetWalkable(cell, onFloor && !blocked);
            }
    }

    public Vector2 CellToWorld(Vector2Int cell) =>
        origin + new Vector2((cell.x + 0.5f) * cellSize, (cell.y + 0.5f) * cellSize);

    public Vector2Int WorldToCell(Vector2 point) =>
        new(Mathf.FloorToInt((point.x - origin.x) / cellSize),
            Mathf.FloorToInt((point.y - origin.y) / cellSize));

    // points to walk through, ending exactly at the target; empty if there is no way
    public List<Vector2> FindPath(Vector2 from, Vector2 to)
    {
        Vector2Int start = NearestWalkable(WorldToCell(from));
        Vector2Int goal = NearestWalkable(WorldToCell(to));
        List<Vector2Int> cells = AStar.FindPath(grid, start, goal);

        var points = new List<Vector2>();
        foreach (Vector2Int cell in cells) points.Add(CellToWorld(cell));
        if (points.Count > 0)
        {
            points.RemoveAt(0);   // the cell the dog already stands in
            points.Add(to);       // finish on the exact spot (even on the bed)
        }
        points = Smooth(points, from);   // remove points the dog can skip by walking straight
        lastPath = points;
        return points;
    }

    // the closest walkable cell, searching in growing rings around the cell
    private Vector2Int NearestWalkable(Vector2Int cell)
    {
        if (grid.IsWalkable(cell)) return cell;
        int maxRing = Mathf.Max(grid.Width, grid.Height);
        for (int ring = 1; ring < maxRing; ring++)
            for (int dx = -ring; dx <= ring; dx++)
                for (int dy = -ring; dy <= ring; dy++)
                {
                    if (Mathf.Abs(dx) != ring && Mathf.Abs(dy) != ring) continue;   // only the ring's edge
                    Vector2Int near = new(cell.x + dx, cell.y + dy);
                    if (grid.IsWalkable(near)) return near;
                }
        return cell;
    }

    void OnDrawGizmos()
    {
        if (!drawGrid || floor == null) return;
        if (grid == null) Build();   // so the grid also shows without pressing Play

        for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int cell = new(x, y);
                Gizmos.color = grid.IsWalkable(cell) ? new Color(0f, 1f, 0f, 0.25f) : new Color(1f, 0f, 0f, 0.15f);
                Gizmos.DrawCube(CellToWorld(cell), Vector3.one * cellSize * 0.9f);
            }

        Gizmos.color = Color.yellow;
        for (int i = 1; i < lastPath.Count; i++) Gizmos.DrawLine(lastPath[i - 1], lastPath[i]);
    }
    // remove points the dog can skip by walking straight (path smoothing)
    private List<Vector2> Smooth(List<Vector2> points, Vector2 from)
    {
        var result = new List<Vector2>();
        Vector2 anchor = from;
        int i = 0;
        while (i < points.Count)
        {
            // the furthest point that can be reached in a straight line from the anchor
            int furthest = i;
            for (int j = points.Count - 1; j > i; j--)
                if (IsClear(anchor, points[j])) { furthest = j; break; }

            result.Add(points[furthest]);
            anchor = points[furthest];
            i = furthest + 1;
        }
        return result;
    }

// true if every small step along the line from a to b is on a walkable cell
    private bool IsClear(Vector2 a, Vector2 b)
    {
        float step = cellSize * 0.25f;   // check 4 times per cell, so corners aren't skipped
        int count = Mathf.CeilToInt(Vector2.Distance(a, b) / step);
        for (int k = 1; k < count; k++)
            if (!grid.IsWalkable(WorldToCell(Vector2.Lerp(a, b, (float)k / count))))
                return false;
        return true;
    }
}