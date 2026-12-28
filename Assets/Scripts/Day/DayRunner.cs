using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

/// Runs a list of tasks, one after another. When the list ends, it records the finished day
/// and moves on to the next scene. It knows nothing about hotspots, the dog, or input.
public class DayRunner : MonoBehaviour
{
    [SerializeField] private List<GameTask> AllTasksInHouse;   // every task object in the scene.
    [SerializeField] private LevelConfig levelWhenPlayedDirectly;
    private List<GameTask> tasks = new(); // the tasks for this day, in order

    [Header("When the day ends")]
    [SerializeField] private GameProgress progress;
    [SerializeField] private string nextSceneName = "DayEnd";

    [Tooltip("This many ignored tasks or more makes the day Quiet")]
    [SerializeField] private int quietDayThreshold = 2;

    [Tooltip("Seconds between one task ending and the next one starting")]
    [SerializeField] private float pauseBetweenTasks = 2.5f;

    private bool waitingForNext;   // true during the pause: no task is running
    [SerializeField] private LiveConfigAsset liveConfig;
    [Header("Listens to")]
    [SerializeField] private GameEvent dogRested;   // when the dog rests, the current task's moment passes

    private int index = -1;
    private int ignoredCount;
    public int TaskNumber => index + 1;      // the current task, counted from 1
    public int TaskCount => tasks.Count;
    public event Action<GameTask> TaskStarted;
    public event Action<GameTask, TaskResult> TaskEnded;
    public event Action<LevelConfig, OwnerMood?> DayStarted;
    public event Action<GameTask> TaskActionStarted;

    void OnEnable()
    {
        if (dogRested != null) dogRested.Raised += SkipCurrent;
    }

    void OnDisable()
    {
        if (dogRested != null) dogRested.Raised -= SkipCurrent;

        // safety net: if the scene unloads in the middle of a task, stop listening to it
        if (index >= 0 && index < tasks.Count)
        {
            tasks[index].Completed -= OnTaskCompleted;
            tasks[index].ActionStarted -= OnTaskActionStarted;
        }
    }
    void Start()
    {
        LevelConfig level = progress != null && progress.SelectedLevel != null ? progress.SelectedLevel : levelWhenPlayedDirectly;
        foreach (TaskId id in level.Tasks)
        {
            GameTask task = AllTasksInHouse.Find(t => t.Id == id);
            if (task != null) tasks.Add(task);

            else Debug.LogWarning($"{level.DisplayName} needs {id} , but the house has no task for it yet.");
        }
        OwnerMood? mood = progress != null ? progress.MoodOverride : null;
        DayStarted?.Invoke(level, mood);
        Next();
    }

    private void Next()
    {
        index++;
        if (index >= tasks.Count)
        {
            FinishDay();
            return;
        }

        Debug.Log($"Starting task {index + 1} of {tasks.Count}: {tasks[index].name}");
        tasks[index].Completed += OnTaskCompleted;
        tasks[index].ActionStarted += OnTaskActionStarted;
        TaskStarted?.Invoke(tasks[index]);
        tasks[index].Begin();
    }

    private void OnTaskCompleted(GameTask task)
    {
        task.Completed -= OnTaskCompleted;
        task.ActionStarted -= OnTaskActionStarted;
        TaskEnded?.Invoke(task, TaskResult.Completed);
        StartCoroutine(NextAfterPause());
    }
    private void OnTaskActionStarted(GameTask task) => TaskActionStarted?.Invoke(task);

    private IEnumerator NextAfterPause()
    {
        waitingForNext = true;
        yield return new WaitForSeconds(pauseBetweenTasks);
        waitingForNext = false;
        Next();
    }
    [ContextMenu("Skip current task")]
    public void SkipCurrent()
    {
        if (waitingForNext || index < 0 || index >= tasks.Count) return;   // no task running

        GameTask task = tasks[index];
        task.Completed -= OnTaskCompleted;  // never complete,
        task.ActionStarted -= OnTaskActionStarted;
        task.Cancel();
        ignoredCount++;
        Debug.Log($"Skipped {task.name} (ignored so far: {ignoredCount})");
        TaskEnded?.Invoke(task, TaskResult.Ignored);
        StartCoroutine(NextAfterPause());
    }
    private async void FinishDay()
    {
        Debug.Log("Day finished");
        int threshold = liveConfig != null ? liveConfig.Current.quietDayThreshold : quietDayThreshold;
        DayOutcome outcome = ignoredCount >= threshold ? DayOutcome.Quiet : DayOutcome.Warm;
        Debug.Log($"Day outcome: {outcome} (ignored {ignoredCount})");

        if (progress != null)
        {
            progress.CompleteDay(outcome);

            // checkpoint: one save per day, at its end; a Dev Test day never overwrites the real save
            if (progress.IsDevTest) Debug.Log("Dev Test day: not saved");
            else if (ProgressSaver.CanSave) await ProgressSaver.SaveAsync(progress);
            else Debug.Log("Guest day: not saved");
        }
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);   // the scene must be in the Build Profiles scene list
    }
}
