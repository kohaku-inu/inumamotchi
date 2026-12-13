using UnityEngine;

// a grid of walkable / blocked cells; plain C#, so it can be unit tested
public class GridMap
{
    private readonly bool[,] walkable;

    public int Width { get; }
    public int Height { get; }

    public GridMap(int width, int height)
    {
        Width = width;
        Height = height;
        walkable = new bool[width, height];   // every cell starts blocked
    }

    public bool InBounds(Vector2Int cell) =>
        cell.x >= 0 && cell.y >= 0 && cell.x < Width && cell.y < Height;

    public bool IsWalkable(Vector2Int cell) => InBounds(cell) && walkable[cell.x, cell.y];

    public void SetWalkable(Vector2Int cell, bool value) => walkable[cell.x, cell.y] = value;
}