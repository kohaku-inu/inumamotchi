using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public enum DogState { Idle, Walking, Acting }
public enum DogAction { Jump, Nudge, Bark, Sit, Lie }

/// The dog character: walks to points and performs actions.
/// Animations are placeholders (hop / squash / wiggle) so you can test without art.
/// Later, replace the bodies of the *Routine methods with Animator triggers.
public class DogController : MonoBehaviour
{
    [SerializeField] private float speed = 3f;      // world units per second
    [SerializeField] private float arriveDistance = 0.05f;   // how close counts as "reached this point"
    [SerializeField] private SpriteRenderer body;   // the dog's sprite, used for flipping
    [SerializeField] private Animator animator;   // the Animator on Visual
    [SerializeField] private FloorGrid floorGrid;
    [SerializeField] private Transform visual;   // the child with the sprite; only this moves when hopping

    [Header("Action timing (seconds)")]
    [SerializeField] private float jumpDuration = 0.4f;
    [SerializeField] private float sitDuration = 0.8f;
    [SerializeField] private float lieDuration = 1.2f;
    [SerializeField] private float wiggleDuration = 0.6f;
    [SerializeField] private float wiggleSpeed = 30f;   // how fast the placeholder wiggle swings
    [SerializeField] private float wiggleAngle = 10f;   // how far it tilts, in degrees

    public DogState State { get; private set; } = DogState.Idle;

    /// Where the dog is currently heading (used by hotspots to tell "arrived" from "just passing").
    public Vector2 MoveTarget { get; private set; }

    private Coroutine moveRoutine;

    // ---------- Movement ----------

    public void MoveTo(Vector2 target, Action onArrived = null)
    {
        if (State == DogState.Acting) return;                  // busy: ignore
        if (moveRoutine != null) StopCoroutine(moveRoutine);   // player changed their mind

        MoveTarget = target;

        List<Vector2> points = floorGrid != null ? floorGrid.FindPath(transform.position, target) : new List<Vector2>();
        if (points.Count == 0) points.Add(target);
        moveRoutine = StartCoroutine(MoveRoutine(points, onArrived));
    }
    // turn to look at a point without moving (the art faces right)
    public void FaceTowards(Vector2 point)
    {
        if (body == null) return;
        float dx = point.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.01f) body.flipX = dx < 0f;   // tiny difference: keep the current direction
    }
    void Update()
    {
        // walking animation exactly while the dog is walking
        if (animator != null) animator.SetBool("IsWalking", State == DogState.Walking);
    }
    private IEnumerator MoveRoutine(List<Vector2> points, Action onArrived)
    {
        State = DogState.Walking;

        foreach (Vector2 point in points)
        {
            while (Vector2.Distance(transform.position, point) > arriveDistance)
            {
                Vector2 next = Vector2.MoveTowards(transform.position, point, speed * Time.deltaTime);

                if (body != null && Mathf.Abs(next.x - transform.position.x) > 0.001f)
                    body.flipX = next.x < transform.position.x;    // assumes the art faces right

                transform.position = next;
                yield return null;                                 // wait one frame
            }
        }

        State = DogState.Idle;
        moveRoutine = null;
        onArrived?.Invoke();
    }

    // ---------- Actions ----------

    public void PerformAction(DogAction action, Action onDone = null)
    {
        if (State == DogState.Acting) return;
        if (moveRoutine != null) { StopCoroutine(moveRoutine); moveRoutine = null; }
        StartCoroutine(ActionRoutine(action, onDone));
    }

    private IEnumerator ActionRoutine(DogAction action, Action onDone)
    {
        State = DogState.Acting;
        Debug.Log($"Dog action: {action}");

        switch (action)
        {
            case DogAction.Jump: yield return Hop(0.6f, jumpDuration); break;
            case DogAction.Sit: yield return Squash(0.7f, sitDuration); break;
            case DogAction.Lie: yield return Squash(0.5f, lieDuration); break;
            default: yield return Wiggle(wiggleDuration); break;   // Nudge, Bark
        }

        State = DogState.Idle;
        onDone?.Invoke();
    }

    // ---------- Placeholder animations ----------

    private IEnumerator Hop(float height, float duration)
    {
        Vector3 start = visual.localPosition;   // local = relative to the Dog, so the Dog itself stays on the floor
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float lift = Mathf.Sin(t / duration * Mathf.PI) * height;
            visual.localPosition = start + Vector3.up * lift;
            yield return null;
        }
        visual.localPosition = start;
    }

    private IEnumerator Squash(float yScale, float hold)
    {
        Vector3 baseScale = transform.localScale;
        transform.localScale = new Vector3(baseScale.x, baseScale.y * yScale, baseScale.z);
        yield return new WaitForSeconds(hold);
        transform.localScale = baseScale;
    }

    private IEnumerator Wiggle(float duration)
    {
        Quaternion start = transform.rotation;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            transform.rotation = start * Quaternion.Euler(0f, 0f, Mathf.Sin(t * wiggleSpeed) * wiggleAngle);
            yield return null;
        }
        transform.rotation = start;
    }
}
