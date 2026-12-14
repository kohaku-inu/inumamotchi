using UnityEngine;

// The careless player: skips some tasks at random, clicks once and waits until the dog stops.
// With the toy, it clicks where the toy is and only clicks again after the dog arrives,
// so the toy has usually slowed down by the time the dog reaches it.
public class SimpleBot : HouseBot
{
    private readonly float skipChance;   // 0.4 = ignores about 4 tasks out of 10

    public SimpleBot(float skipChance) : base($"SimpleBot(skip {skipChance:P0})")
    {
        this.skipChance = skipChance;
    }

    protected override bool DecideToSkip() => Random.value < skipChance;

    protected override bool WantsToClick(bool targetIsToy) => dog.State == DogState.Idle;
}
