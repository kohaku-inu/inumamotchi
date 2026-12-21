using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// the dog's thought bubble: a picture of the target when a task starts,
// and a short reaction picture when it is completed (pictures and timing are placeholders for now)
public class DogBubble : MonoBehaviour
{
    [Serializable]
    private class TaskPictures
    {
        public TaskId task;
        public Sprite before;    // the clue: bowl, leash, bed...
        public Sprite after;     // the reaction; empty = the default
    }

    [SerializeField] private DayRunner dayRunner;
    [SerializeField] private SpriteRenderer background;   // the bubble shape
    [SerializeField] private SpriteRenderer icon;         // the picture inside it
    [SerializeField] private List<TaskPictures> pictures = new();
    [SerializeField] private Sprite defaultBefore;        // for tasks without their own picture yet
    [SerializeField] private Sprite defaultAfter;

    [Header("Timing in seconds (the same for every task for now)")]
    [SerializeField] private float showTime = 2f;
    [SerializeField] private float fadeTime = 0.25f;

    // pictures wait here and are shown one after another, so a reaction isn't
    // replaced at once by the next task's clue (both events come in the same frame)
    private readonly Queue<Sprite> queue = new();
    private Coroutine routine;

    void Awake() => SetAlpha(0f);   // hidden until the first picture

    void OnEnable()
    {
        dayRunner.TaskStarted += OnTaskStarted;
        dayRunner.TaskEnded += OnTaskEnded;
    }

    void OnDisable()
    {
        dayRunner.TaskStarted -= OnTaskStarted;
        dayRunner.TaskEnded -= OnTaskEnded;
    }

    private void OnTaskStarted(GameTask task)
    {
        TaskPictures p = pictures.Find(x => x.task == task.Id);
        Enqueue(p != null && p.before != null ? p.before : defaultBefore);
    }

    private void OnTaskEnded(GameTask task, TaskResult result)
    {
        if (result != TaskResult.Completed) return;   // an ignored task gets no reaction
        TaskPictures p = pictures.Find(x => x.task == task.Id);
        Enqueue(p != null && p.after != null ? p.after : defaultAfter);
    }

    private void Enqueue(Sprite sprite)
    {
        if (sprite == null) return;
        queue.Enqueue(sprite);
        if (routine == null) routine = StartCoroutine(PlayQueue());
    }

    private IEnumerator PlayQueue()
    {
        while (queue.Count > 0)
        {
            icon.sprite = queue.Dequeue();
            yield return Fade(0f, 1f);
            yield return new WaitForSeconds(showTime);
            yield return Fade(1f, 0f);
        }
        routine = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            SetAlpha(Mathf.Lerp(from, to, t / fadeTime));
            yield return null;
        }
        SetAlpha(to);
    }

    private void SetAlpha(float a)
    {
        Color c = background.color;
        c.a = a;
        background.color = c;

        c = icon.color;
        c.a = a;
        icon.color = c;
    }
}