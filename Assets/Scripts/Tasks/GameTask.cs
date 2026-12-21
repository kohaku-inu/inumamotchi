using System;
using UnityEngine;

/// The contract every task follows: someone calls Begin(), the task does its own thing,
/// and announces Completed when it is done. The task decides HOW it plays; nobody else does.
public abstract class GameTask : MonoBehaviour
{
    [SerializeField] private TaskId id;
    public event Action<GameTask> Completed;
    public event Action<GameTask> ActionStarted;   // the dog has started this task's action
    public TaskId Id => id;

    /// Each concrete task overrides this with its own flow.
    public abstract void Begin();
    public abstract void Cancel();
    /// Subclasses call this when they are finished.
    protected void Complete()
    {
        Completed?.Invoke(this);
    }
    // subclasses call this when the dog starts the task's action
    protected void StartAction() => ActionStarted?.Invoke(this);
}
