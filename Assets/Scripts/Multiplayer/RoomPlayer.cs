using Fusion;
using UnityEngine;

// one player in the room; Fusion creates a copy of it in every player's game
public class RoomPlayer : NetworkBehaviour
{
    [SerializeField] private RoomRoster roster;

    // [Networked]: when the owner of this object changes it, Fusion sends it to everyone
    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public NetworkString<_32> PlayerName { get; set; }

    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public int TrustInRoom { get; set; }

    // the room's shared clock when TrustInRoom last went up: with equal Trust, the earlier player is first
    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public float TrustTime { get; set; }

    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public TaskId CurrentTask { get; set; }

    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public int TaskNumber { get; set; }     // 0 = not in a day yet

    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public int TaskCount { get; set; }

    [Networked, OnChangedRender(nameof(OnValueChanged))]
    public NetworkBool DayFinished { get; set; }

    // Fusion's version of Start: networked values can be used only from here on
    public override void Spawned()
    {
        Runner.MakeDontDestroyOnLoad(gameObject);   // stay alive when the house scene loads
        roster.Add(this);
    }

    // Fusion's version of OnDestroy: the player left the room
    public override void Despawned(NetworkRunner runner, bool hasState) => roster.Remove(this);

    private void OnValueChanged() => roster.NotifyChanged();
}