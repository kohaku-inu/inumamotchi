using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Question 5: what is the largest clearance that still lets the dog reach every hotspot?
// For each clearance it rebuilds the grid and asks FloorGrid for a path to every StandPoint.
public class ClearanceTests
{
    private const string HouseScene = "DayInHouse";
    private static readonly float[] Candidates = { 0.1f, 0.15f, 0.2f, 0.25f, 0.3f, 0.35f, 0.4f };

    [UnityTest]
    public IEnumerator LargestClearanceThatReachesEveryHotspot()
    {
        SceneManager.LoadScene(HouseScene);
        while (SceneManager.GetActiveScene().name != HouseScene) yield return null;
        yield return null;

        FloorGrid grid = Object.FindFirstObjectByType<FloorGrid>();
        DogController dog = Object.FindFirstObjectByType<DogController>();
        StandZone[] zones = Object.FindObjectsByType<StandZone>(FindObjectsSortMode.None);
        Assert.IsNotNull(grid, "No FloorGrid in the house scene");

        // clearance is private in FloorGrid; the test reads and sets it without changing the game's code
        FieldInfo clearanceField = typeof(FloorGrid).GetField("clearance", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(clearanceField, "FloorGrid has no field called 'clearance'");
        float original = (float)clearanceField.GetValue(grid);

        // the dog has arrived when its circle touches the StandPoint's circle
        float dogRadius = dog.GetComponent<CircleCollider2D>().radius * dog.transform.lossyScale.x;

        var report = new StringBuilder($"===== Q5 clearance (current value {original}) =====\n");
        float largestWorking = -1f;

        foreach (float clearance in Candidates)
        {
            clearanceField.SetValue(grid, clearance);
            grid.Build();

            var unreachable = new List<string>();
            foreach (StandZone zone in zones)
            {
                Hotspot hotspot = zone.GetComponentInParent<Hotspot>();
                CircleCollider2D circle = zone.GetComponent<CircleCollider2D>();
                float reach = dogRadius + circle.radius * zone.transform.lossyScale.x;

                List<Vector2> path = grid.FindPath(dog.transform.position, hotspot.StandPosition);
                bool reached = path.Count > 0 && Vector2.Distance(path[path.Count - 1], hotspot.StandPosition) <= reach;
                if (!reached) unreachable.Add(hotspot.name);
            }

            report.AppendLine(unreachable.Count == 0
                ? $"clearance {clearance}: all {zones.Length} hotspots reachable"
                : $"clearance {clearance}: can't reach {string.Join(", ", unreachable)}");

            if (unreachable.Count == 0) largestWorking = clearance;
        }

        clearanceField.SetValue(grid, original);   // put the scene back the way it was
        grid.Build();

        report.AppendLine($"Answer: largest clearance that reaches every hotspot = {largestWorking}");
        Debug.Log(report.ToString());

        Assert.GreaterOrEqual(largestWorking, original,
            "With the CURRENT clearance some hotspots are unreachable. See the list above.");
    }
}
