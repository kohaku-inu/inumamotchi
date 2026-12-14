// The attentive player: never skips a task.
// With the toy, it keeps re-clicking it while the dog runs, so the dog follows the moving toy
// and catches it while it still rolls fast (a good catch).
public class SmartBot : HouseBot
{
    public SmartBot() : base("SmartBot") { }

    protected override bool DecideToSkip() => false;

    protected override bool WantsToClick(bool targetIsToy)
    {
        if (targetIsToy) return true;            // chase: aim again at the toy's current position
        return dog.State == DogState.Idle;       // other tasks: one click is enough
    }
}
