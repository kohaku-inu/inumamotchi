using UnityEngine;

// a meal in two steps, as in the design:
// 1) the dog nudges the owner, and the owner goes to eat
// 2) then the bowl glows, the dog sits at it, and the task is done
// used by Breakfast now, and by Dinner later
public class MealTask : GameTask
{
    [SerializeField] private DogController dog;
    [SerializeField] private ClickInput input;

    [Header("Step 1: the owner")]
    [SerializeField] private Hotspot ownerHotspot;
    [SerializeField] private DogAction ownerAction = DogAction.Nudge;

    [Header("Step 2: the bowl")]
    [SerializeField] private Hotspot bowlHotspot;
    [SerializeField] private DogAction bowlAction = DogAction.Sit;

    [Header("Optional")]
    [SerializeField] private ScentEmitter scent;     // leave empty for meals without a scent trail

    [Header("Progress")]
    [SerializeField] private GameProgress progress;
    [SerializeField] private int trustReward = 1;
    [SerializeField] private LiveConfigAsset liveConfig;

    public override void Begin()
    {
        ownerHotspot.Activated += OnOwnerReached;
        ownerHotspot.SetActive(true);

        if (scent != null) scent.StartEmitting();
    }

    public override void Cancel()
    {
        Cleanup();
    }

    // step 1: the dog reached the owner and nudges; this is the action the owner reacts to
    private void OnOwnerReached(Hotspot arrivedAt)
    {
        ownerHotspot.Activated -= OnOwnerReached;
        ownerHotspot.SetActive(false);

        input.InputLocked = true;
        dog.FaceTowards(arrivedAt.LookPosition);
        StartAction();                                // the owner gets GoEat here
        dog.PerformAction(ownerAction, OnOwnerActionDone);
    }

    // after the nudge: the bowl becomes the next target
    private void OnOwnerActionDone()
    {
        input.InputLocked = false;

        bowlHotspot.Activated += OnBowlReached;
        bowlHotspot.SetActive(true);
    }

    // step 2: the dog reached the bowl and sits
    private void OnBowlReached(Hotspot arrivedAt)
    {
        Cleanup();

        input.InputLocked = true;
        dog.FaceTowards(arrivedAt.LookPosition);
        dog.PerformAction(bowlAction, OnBowlActionDone);
    }

    private void OnBowlActionDone()
    {
        input.InputLocked = false;

        if (progress != null)
            progress.AddTrust(Mathf.RoundToInt(trustReward * liveConfig.TrustMultiplier));

        Complete();
    }

    // turn off both steps: safe to call at any point (unsubscribing twice does nothing)
    private void Cleanup()
    {
        ownerHotspot.Activated -= OnOwnerReached;
        ownerHotspot.SetActive(false);
        bowlHotspot.Activated -= OnBowlReached;
        bowlHotspot.SetActive(false);

        if (scent != null) scent.StopEmitting();
    }
}