using System;
using System.Collections.Generic;
using UnityEngine;

// the players in the room right now, stored in an asset so the UI can read it from any scene
[CreateAssetMenu(fileName = "RoomRoster", menuName = "Inumamotchi/Room Roster")]
public class RoomRoster : ScriptableObject
{
    [NonSerialized] private readonly List<RoomPlayer> players = new();
    public IReadOnlyList<RoomPlayer> Players => players;
    public RoomPlayer Me => players.Find(player => player.HasStateAuthority);   // this computer's player; null = not in a room
    public event Action Changed;

    public void Add(RoomPlayer player)
    {
        players.Add(player);
        Changed?.Invoke();
    }

    public void Remove(RoomPlayer player)
    {
        players.Remove(player);
        Changed?.Invoke();
    }

    // a player already in the list changed one of its values
    public void NotifyChanged() => Changed?.Invoke();
}