// the owner's mood when a day starts (names can change once step 6 settles them)
public enum OwnerMood
{
    Bright,      // a good stretch: the owner acts on their own
    Good,      // a normal good day
    Drift,     // sliding down: quieter house, sleeps longer, not yet a bad day
    Low,       // bad day: ladders need 1 rung
    VeryLow,   // bad day: 2 rungs
    Lowest     // bad day: 3 rungs
}