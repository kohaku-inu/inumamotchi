using System.Collections.Generic;
using TMPro;
using UnityEngine;

// prints the day's events in a corner of the screen, so they can be seen while playing
public class EventLogOverlay : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private DayRunner dayRunner;
    [SerializeField] private OwnerController owner;   // optional: logs the owner's state changes
    [SerializeField] private int maxLines = 8;

    private readonly Queue<string> lines = new();

    void OnEnable()
    {
        dayRunner.DayStarted += OnDayStarted;
        dayRunner.TaskStarted += OnTaskStarted;
        dayRunner.TaskEnded += OnTaskEnded;
        if (owner != null) owner.StateChanged += OnOwnerChanged;
    }

    void OnDisable()
    {
        dayRunner.DayStarted -= OnDayStarted;
        dayRunner.TaskStarted -= OnTaskStarted;
        dayRunner.TaskEnded -= OnTaskEnded;
        if (owner != null) owner.StateChanged -= OnOwnerChanged;
    }

    // mood?.ToString() is null when there's no mood, and ?? then uses "Auto"
    private void OnDayStarted(LevelConfig level, OwnerMood? mood) =>
        Add($"DAY {level.DisplayName}, mood {mood?.ToString() ?? "Auto"}");
    private void OnTaskStarted(GameTask task) => Add($"START {task.Id}");
    private void OnTaskEnded(GameTask task, TaskResult result) => Add($"END {task.Id}: {result}");
    private void OnOwnerChanged(OwnerState from, OwnerState to, RequestSource source) =>
        Add($"OWNER {from} -> {to} ({source})");
    private void Add(string line)
    {
        // keep only the newest lines
        lines.Enqueue($"{Time.time:0.0}s  {line}");
        while (lines.Count > maxLines) lines.Dequeue();
        label.text = string.Join("\n", lines);
    }
}