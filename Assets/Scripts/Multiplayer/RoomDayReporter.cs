using UnityEngine;

// in the house: copies this player's day into their RoomPlayer, so the others can see it
// does nothing when the player isn't in a room
public class RoomDayReporter : MonoBehaviour
{
    [SerializeField] private RoomRoster roster;
    [SerializeField] private GameProgress progress;
    [SerializeField] private DayRunner dayRunner;

    private int trustAtStart;   // Trust today = Trust now - this

    void OnEnable()
    {
        dayRunner.DayStarted += OnDayStarted;
        dayRunner.TaskStarted += OnTaskStarted;
        dayRunner.TaskEnded += OnTaskEnded;
        progress.TrustChanged += OnTrustChanged;
    }

    void OnDisable()
    {
        dayRunner.DayStarted -= OnDayStarted;
        dayRunner.TaskStarted -= OnTaskStarted;
        dayRunner.TaskEnded -= OnTaskEnded;
        progress.TrustChanged -= OnTrustChanged;
    }

    private void OnDayStarted(LevelConfig level, OwnerMood? mood)
    {
        RoomPlayer me = roster.Me;   // null if not in a room, or still connecting
        int scoreSoFar = me != null ? me.TrustInRoom : 0;

        // continue from the score this player already has in the room
        trustAtStart = progress.Trust - scoreSoFar;
        if (me != null) me.DayFinished = false;
    }

    private void OnTaskStarted(GameTask task)
    {
        RoomPlayer me = roster.Me;
        if (me == null) return;
        me.CurrentTask = task.Id;
        me.TaskNumber = dayRunner.TaskNumber;
        me.TaskCount = dayRunner.TaskCount;
    }

    private void OnTaskEnded(GameTask task, TaskResult result)
    {
        RoomPlayer me = roster.Me;
        if (me == null) return;
        if (dayRunner.TaskNumber == dayRunner.TaskCount) me.DayFinished = true;   // that was the last task
    }

    private void OnTrustChanged(int trust)
    {
        RoomPlayer me = roster.Me;
        if (me == null) return;
        me.TrustInRoom = trust - trustAtStart;
        me.TrustTime = me.Runner.SimulationTime;
    }
}