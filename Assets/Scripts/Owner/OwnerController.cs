using System;
using System.Collections;
using UnityEngine;

// the owner: a state machine that changes state only when it receives a request,
// from the dog (a task event) or from itself (its own timer)
public class OwnerController : MonoBehaviour
{
    [SerializeField] private DayRunner dayRunner;
    [SerializeField] private SpriteRenderer body;          // the owner's sprite, tinted per state for now

    [Header("Timing in seconds (placeholders)")]
    [SerializeField] private float stirTime = 1f;          // waking alone: how long the owner stirs before sitting up
    [SerializeField] private float wakeAloneDelay = 3f;    // Wake ignored: the owner wakes up alone after this

    public OwnerState State { get; private set; } = OwnerState.Asleep;

    // from, to, and who asked
    public event Action<OwnerState, OwnerState, RequestSource> StateChanged;

    void OnEnable()
    {
        dayRunner.TaskActionStarted += OnTaskActionStarted;
        dayRunner.TaskEnded += OnTaskEnded;
    }

    void OnDisable()
    {
        dayRunner.TaskActionStarted -= OnTaskActionStarted;
        dayRunner.TaskEnded -= OnTaskEnded;
    }

    void Start() => ApplyLook();

    // the dog starts its action: for Wake, the jump wakes the owner
    private void OnTaskActionStarted(GameTask task)
    {
        if (task.Id == TaskId.Wake) Request(OwnerRequest.WakeUp, RequestSource.Dog);
    }

    // the task is over: completed, the owner sits up; ignored, the owner wakes up alone later
    private void OnTaskEnded(GameTask task, TaskResult result)
    {
        if (task.Id != TaskId.Wake) return;

        if (result == TaskResult.Completed)
            Request(OwnerRequest.SitUp, RequestSource.Dog);
        else
            StartCoroutine(WakeAlone());
    }

    // the owner's own timer: wakes up late and slowly, with no help from the dog
    private IEnumerator WakeAlone()
    {
        yield return new WaitForSeconds(wakeAloneDelay);
        Request(OwnerRequest.WakeUp, RequestSource.Self);
        yield return new WaitForSeconds(stirTime);
        Request(OwnerRequest.SitUp, RequestSource.Self);
    }

    // the only way in: every state change starts with a request,
    // and the current state decides whether to accept it
    public void Request(OwnerRequest request, RequestSource source)
    {
        switch (State)
        {
            case OwnerState.Asleep:
                if (request == OwnerRequest.WakeUp) ChangeState(OwnerState.Stirring, source);
                break;

            case OwnerState.Stirring:
                if (request == OwnerRequest.SitUp) ChangeState(OwnerState.SittingUp, source);
                break;

                // the other states ignore requests they don't handle yet
        }
    }

    private void ChangeState(OwnerState next, RequestSource source)
    {
        OwnerState previous = State;
        State = next;
        ApplyLook();
        StateChanged?.Invoke(previous, next, source);
        Debug.Log($"Owner: {previous} -> {next} (asked by {source})");
    }

    // placeholder look until the real sprites exist
    private void ApplyLook()
    {
        if (body == null) return;
        body.color = State switch
        {
            OwnerState.Asleep => new Color(0.5f, 0.5f, 0.75f),     // dim blue: sleeping
            OwnerState.Stirring => new Color(0.8f, 0.8f, 0.95f),   // lighter: waking
            _ => Color.white,                                      // normal
        };
    }
}