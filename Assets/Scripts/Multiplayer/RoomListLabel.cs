using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

// the live board: everyone in the room, sorted by Trust in the room
public class RoomListLabel : MonoBehaviour
{
    [SerializeField] private RoomRoster roster;
    [SerializeField] private TMP_Text label;
    [SerializeField] private GameObject panel;   // optional: hidden when nobody is in the room
    void OnEnable()
    {
        roster.Changed += Refresh;
        Refresh();
    }

    void OnDisable() => roster.Changed -= Refresh;

    private void Refresh()
    {
        List<RoomPlayer> sorted = new(roster.Players);   // a copy, so the roster's own order doesn't change
        sorted.Sort(Compare);

        StringBuilder text = new();
        for (int i = 0; i < sorted.Count; i++)
            text.AppendLine($"{i + 1}. {Describe(sorted[i])}");
        label.text = text.ToString();
        if (panel != null) panel.SetActive(sorted.Count > 0);
    }

    // like strcmp in C: negative = a comes first
    private static int Compare(RoomPlayer a, RoomPlayer b)
    {
        int byTrust = b.TrustInRoom.CompareTo(a.TrustInRoom);                  // more Trust first
        return byTrust != 0 ? byTrust : a.TrustTime.CompareTo(b.TrustTime);  // same Trust: who got there first
    }

    private static string Describe(RoomPlayer player)
    {
        string name = player.HasStateAuthority ? $"{player.PlayerName} (you)" : $"{player.PlayerName}";
        if (player.TaskNumber == 0) return $"{name}   in the menu";

        string task = player.DayFinished
            ? "day finished"
            : $"{player.CurrentTask} {player.TaskNumber}/{player.TaskCount}";
        return $"{name}   {player.TrustInRoom}   {task}";
    }
}