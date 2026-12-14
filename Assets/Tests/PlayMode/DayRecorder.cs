using UnityEngine;

// What happened in one played day. One row in the results file.
public class DayRecord
{
    public string bot;
    public string level;
    public int day;
    public int completed;          // tasks done
    public int ignored;            // tasks skipped (Q1)
    public int trustGained;        // (Q2)
    public float catchSpeed = -1;  // toy speed when caught, -1 = no catch today (Q3)
    public float duration;         // game seconds from the first task to the end of the day (Q4)
    public int stuck;              // tasks the bot gave up on
}

// Listens to the game's events during one day and fills a DayRecord.
// The connection is one-way: this class subscribes to the game, the game knows nothing about it.
public class DayRecorder
{
    private DayRunner runner;
    private GameProgress progress;
    private Toy toy;
    private DayRecord record;

    private int trustAtStart;
    private int toyTouches;
    private float startTime;

    public int TasksEnded => record.completed + record.ignored;

    public void Begin(DayRunner runner, GameProgress progress, Toy toy, DayRecord record)
    {
        this.runner = runner;
        this.progress = progress;
        this.toy = toy;
        this.record = record;

        trustAtStart = progress.Trust;
        toyTouches = 0;
        startTime = Time.time;

        runner.TaskEnded += OnTaskEnded;
        progress.TrustChanged += OnTrustChanged;
        if (toy != null) toy.TouchedByDog += OnToyTouched;
    }

    public void End()
    {
        // always unsubscribe: GameProgress is an asset and lives on after the scene is gone
        runner.TaskEnded -= OnTaskEnded;
        progress.TrustChanged -= OnTrustChanged;
        if (toy != null) toy.TouchedByDog -= OnToyTouched;

        record.duration = Time.time - startTime;
    }

    private void OnTaskEnded(GameTask task, TaskResult result)
    {
        if (result == TaskResult.Completed) record.completed++;
        else record.ignored++;
    }

    private void OnTrustChanged(int trust) => record.trustGained = trust - trustAtStart;

    // PlayTask: the 1st touch is the fetch (then the owner throws), the 2nd touch is the catch
    private void OnToyTouched(float speed)
    {
        toyTouches++;
        if (toyTouches == 2) record.catchSpeed = speed;
    }
}
