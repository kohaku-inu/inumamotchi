using Fusion;
using UnityEngine;

// one player in the room; Fusion creates a copy of it in every player's game
public class RoomPlayer : NetworkBehaviour
{
    [SerializeField] private RoomRoster roster;

    // [Networked]: when the owner of this object changes it, Fusion sends it to everyone
    [Networked, OnChangedRender(nameof(OnNameChanged))]
    public NetworkString<_32> PlayerName { get; set; }

    // Fusion's version of Start: networked values can be used only from here on
    public override void Spawned()
    {
        Runner.MakeDontDestroyOnLoad(gameObject);   // stay alive when the house scene loads
        roster.Add(this);
    }

    // Fusion's version of OnDestroy: the player left the room
    public override void Despawned(NetworkRunner runner, bool hasState) => roster.Remove(this);

    private void OnNameChanged() => roster.NotifyChanged();
}