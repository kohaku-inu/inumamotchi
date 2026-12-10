using System.Collections.Generic;
using UnityEngine;

public enum TaskId { Wake, Breakfast, Walk, LunchNudge, FetchPost, DeskBreak, Guard, Play, Dinner, Bedtime }
public enum NightStopId { Desk, Kitchen, Sofa }

[CreateAssetMenu(menuName = "Inumamotchi/Level Config")]
public class LevelConfig : ScriptableObject
{
    [SerializeField] private string displayName = "Easy";
    [SerializeField] private List<TaskId> tasks = new();            // the day's tasks, in order
    [SerializeField, Range(0, 3)] private int escalationDepth;      // Tutorial 0, Easy 1, Normal 2, Hard 3
    [SerializeField] private List<TaskId> tasksWithLadder = new();  // Easy: Wake, Breakfast, Dinner
    [SerializeField] private List<NightStopId> nightStops = new();  // used only on a bad day
    [SerializeField] private bool badDaysAllowed = true;            // Tutorial: false

    public string DisplayName => displayName;
    public IReadOnlyList<TaskId> Tasks => tasks;
    public int EscalationDepth => escalationDepth;
    public IReadOnlyList<NightStopId> NightStops => nightStops;
    public bool BadDaysAllowed => badDaysAllowed;
    public bool HasLadder(TaskId id) => tasksWithLadder.Contains(id);
}