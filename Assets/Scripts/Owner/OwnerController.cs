using System;
using System.Collections;
using UnityEngine;

// the owner: a state machine that changes state only when it receives a request,
// from the dog (a task event) or from itself (its own timer)
public class OwnerController : MonoBehaviour
{
    [SerializeField] private DayRunner dayRunner;
    [SerializeField] private SpriteRenderer body;          // the owner's sprite, tinted per state for now

    [Header("Spots (empty objects under OwnerSpots)")]
    [SerializeField] private Transform bedSpot;            // where the day starts
    [SerializeField] private Transform tableSpot;          // where the owner eats

    [Header("Timing in seconds (placeholders)")]
    [SerializeField] private float stirTime = 1f;          // waking alone: how long the owner stirs before sitting up
    [SerializeField] private float wakeAloneDelay = 3f;    // Wake ignored: the owner wakes up alone after this
    [SerializeField] private float fadeTime = 0.2f;        // fade out and fade in when the owner jumps to a spot
    [SerializeField] private float eatTime = 3f;           // how long the owner eats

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

    void Start()
    {
        if (bedSpot != null) transform.position = bedSpot.position;   // the day starts with the owner in bed
        ApplyLook();
    }

    // the dog starts its action: Wake wakes the owner, Breakfast sends the owner to eat
    private void OnTaskActionStarted(GameTask task)
    {
        if (task.Id == TaskId.Wake) Request(OwnerRequest.WakeUp, RequestSource.Dog);
        else if (task.Id == TaskId.Breakfast) Request(OwnerRequest.GoEat, RequestSource.Dog);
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

            case OwnerState.SittingUp:
                if (request == OwnerRequest.GoEat) StartCoroutine(GoEat(source));
                break;

                // the other states ignore requests they don't handle yet
        }
    }

    // an accepted GoEat request: get to the table, eat, then be idle.
    // these steps belong to the request, so nothing outside can skip them
    private IEnumerator GoEat(RequestSource source)
    {
        ChangeState(OwnerState.Moving, source);
        yield return MoveTo(tableSpot);
        ChangeState(OwnerState.Eating, source);
        yield return new WaitForSeconds(eatTime);
        ChangeState(OwnerState.Idle, RequestSource.Self);   // finishes eating on their own time
    }

    // the one place that decides HOW the owner gets to a spot.
    // for now: fade out, jump, fade in. later: walk along an A* path, and nothing that calls it changes
    private IEnumerator MoveTo(Transform spot)
    {
        if (spot == null)
        {
            Debug.LogWarning("Owner: a spot is not assigned in the Inspector");
            yield break;
        }

        yield return Fade(1f, 0f);
        transform.position = spot.position;
        yield return Fade(0f, 1f);
    }

    // changes only the sprite's alpha, so the colour tint per state stays
    private IEnumerator Fade(float from, float to)
    {
        if (body == null) yield break;

        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            SetAlpha(Mathf.Lerp(from, to, t / fadeTime));
            yield return null;                                   // wait one frame
        }
        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        Color color = body.color;
        color.a = alpha;
        body.color = color;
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