using System.Text;
using TMPro;
using UnityEngine;

// shows the names of everyone in the room
public class RoomListLabel : MonoBehaviour
{
    [SerializeField] private RoomRoster roster;
    [SerializeField] private TMP_Text label;

    void OnEnable()
    {
        roster.Changed += Refresh;
        Refresh();
    }

    void OnDisable() => roster.Changed -= Refresh;

    private void Refresh()
    {
        StringBuilder text = new();
        foreach (RoomPlayer player in roster.Players)
            text.AppendLine(player.HasStateAuthority ? $"{player.PlayerName} (you)" : $"{player.PlayerName}");
        label.text = text.ToString();
    }
}