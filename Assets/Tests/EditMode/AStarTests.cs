using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// unit tests for the A* pathfinding: plain C#, no scene needed
public class AStarTests
{
    // a grid where every cell is walkable
    private static GridMap OpenGrid(int width, int height)
    {
        var grid = new GridMap(width, height);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                grid.SetWalkable(new Vector2Int(x, y), true);
        return grid;
    }

    // length of a path, counting a diagonal step as √2
    private static float Length(List<Vector2Int> path)
    {
        float length = 0f;
        for (int i = 1; i < path.Count; i++)
        {
            Vector2Int d = path[i] - path[i - 1];
            length += (d.x != 0 && d.y != 0) ? 1.41421356f : 1f;
        }
        return length;
    }

    [Test]
    public void SameCell_ReturnsJustThatCell()
    {
        List<Vector2Int> path = AStar.FindPath(OpenGrid(5, 5), new(2, 2), new(2, 2));
        Assert.AreEqual(1, path.Count);
        Assert.AreEqual(new Vector2Int(2, 2), path[0]);
    }

    [Test]
    public void OpenGrid_FindsShortestPath()
    {
        // from (0,0) to (4,2) the shortest way is 2 diagonal + 2 straight steps
        List<Vector2Int> path = AStar.FindPath(OpenGrid(5, 5), new(0, 0), new(4, 2));
        Assert.AreEqual(new Vector2Int(0, 0), path[0]);
        Assert.AreEqual(new Vector2Int(4, 2), path[^1]);
        Assert.AreEqual(2 * 1.41421356f + 2f, Length(path), 0.001f);
    }

    [Test]
    public void Wall_PathGoesThroughTheGapAndNeverThroughBlockedCells()
    {
        var grid = OpenGrid(7, 7);
        for (int y = 0; y < 6; y++) grid.SetWalkable(new Vector2Int(3, y), false);   // a wall with a gap at the top

        List<Vector2Int> path = AStar.FindPath(grid, new(0, 0), new(6, 0));

        Assert.IsNotEmpty(path);
        foreach (Vector2Int cell in path)
            Assert.IsTrue(grid.IsWalkable(cell), $"{cell} is blocked");
        Assert.Contains(new Vector2Int(3, 6), path, "the path should use the gap");
    }

    [Test]
    public void NoCornerCutting_BetweenTwoBlockedCells()
    {
        // (0,0) can only reach (1,1) diagonally, squeezing between two blocked cells: not allowed
        var grid = OpenGrid(3, 3);
        grid.SetWalkable(new Vector2Int(1, 0), false);
        grid.SetWalkable(new Vector2Int(0, 1), false);

        Assert.IsEmpty(AStar.FindPath(grid, new(0, 0), new(1, 1)));
    }

    [Test]
    public void WalledOffGoal_ReturnsEmpty()
    {
        var grid = OpenGrid(5, 5);
        for (int x = 0; x < 5; x++) grid.SetWalkable(new Vector2Int(x, 2), false);   // a full wall across the middle

        Assert.IsEmpty(AStar.FindPath(grid, new(0, 0), new(4, 4)));
    }

    [Test]
    public void BlockedStartOrGoal_ReturnsEmpty()
    {
        var grid = OpenGrid(5, 5);
        grid.SetWalkable(new Vector2Int(0, 0), false);

        Assert.IsEmpty(AStar.FindPath(grid, new(0, 0), new(4, 4)));
        Assert.IsEmpty(AStar.FindPath(grid, new(4, 4), new(0, 0)));
    }

    [Test]
    public void EveryStep_MovesToANeighbourCell()
    {
        List<Vector2Int> path = AStar.FindPath(OpenGrid(6, 6), new(0, 5), new(5, 0));
        for (int i = 1; i < path.Count; i++)
        {
            Vector2Int d = path[i] - path[i - 1];
            Assert.LessOrEqual(Mathf.Abs(d.x), 1);
            Assert.LessOrEqual(Mathf.Abs(d.y), 1);
        }
    }

    [Test]
    public void OutsideTheGrid_IsNotWalkable()
    {
        var grid = OpenGrid(3, 3);
        Assert.IsFalse(grid.IsWalkable(new Vector2Int(-1, 0)));
        Assert.IsFalse(grid.IsWalkable(new Vector2Int(3, 3)));
    }
}