using UnityEngine;

// A pretend player. The test calls Tick() once per frame, and the bot decides what to "click".
// It only uses the game's public methods (Hotspot.Interact) - the game never knows the bot exists.
public abstract class HouseBot
{
    public string Name { get; }
    public int StuckCount { get; private set; }   // tasks the bot gave up on because they took too long

    protected DogController dog;
    protected Hotspot sunbeam;     // the rest spot: resting there skips the current task
    protected Toy toy;

    private int taskIndex = -1;    // which task we are on, counted from the TaskEnded events
    private float taskStartTime;
    private bool skipThisTask;
    private float nextClickTime;

    private const float MinClickGap = 0.3f;   // even a fast player doesn't click every frame

    protected HouseBot(string name) { Name = name; }

    // called at the start of every day, after the house scene has loaded
    public void StartDay(DogController dog, Hotspot sunbeam, Toy toy)
    {
        this.dog = dog;
        this.sunbeam = sunbeam;
        this.toy = toy;
        taskIndex = -1;
        StuckCount = 0;
        nextClickTime = 0f;
    }

    // tasksEnded: how many TaskEnded events happened so far today (the test counts them)
    public void Tick(int tasksEnded, float taskTimeout)
    {
        if (dog == null) return;                       // the scene is unloading
        if (dog.State == DogState.Acting) return;      // the dog is busy, a real player would wait

        if (tasksEnded != taskIndex)                   // a new task started
        {
            taskIndex = tasksEnded;
            taskStartTime = Time.time;
            skipThisTask = DecideToSkip();
        }

        Hotspot target = FindTaskHotspot();
        if (target == null) return;                    // between tasks

        // edge case: the task can't be finished (toy rolled under furniture, unreachable spot...)
        if (!skipThisTask && Time.time - taskStartTime > taskTimeout)
        {
            skipThisTask = true;
            StuckCount++;
            Debug.LogWarning($"{Name}: gave up on {target.name} after {taskTimeout} s");
        }

        if (skipThisTask)
        {
            // go rest in the sunbeam; click only when idle, so the walk there isn't restarted
            if (dog.State == DogState.Idle && Time.time >= nextClickTime) Click(sunbeam);
            return;
        }

        bool isToy = target.GetComponentInParent<Toy>() != null;
        if (Time.time >= nextClickTime && WantsToClick(isToy)) Click(target);
    }

    // true = this bot ignores the new task (lets the dog rest instead)
    protected abstract bool DecideToSkip();

    // true = click the task's hotspot now
    protected abstract bool WantsToClick(bool targetIsToy);

    private void Click(Hotspot hotspot)
    {
        hotspot.Interact(dog);                         // the same call ClickInput makes for a real click
        nextClickTime = Time.time + MinClickGap;
    }

    // the active hotspot of the current task (the sunbeam is always active, so skip it)
    private Hotspot FindTaskHotspot()
    {
        foreach (Hotspot h in Object.FindObjectsByType<Hotspot>(FindObjectsSortMode.None))
            if (h.IsActive && h != sunbeam) return h;
        return null;
    }
}
