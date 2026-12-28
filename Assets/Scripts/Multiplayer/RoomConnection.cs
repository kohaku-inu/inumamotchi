using Fusion;
using TMPro;
using Unity.Services.Authentication;
using UnityEngine;

// joins an online room and adds this player to it
public class RoomConnection : MonoBehaviour
{
    [SerializeField] private RoomPlayer playerPrefab;
    [SerializeField] private string roomName = "inu-test";
    [SerializeField] private TMP_Text statusText;

    private NetworkRunner runner;   // Fusion's connection to the room
    void Start()
    {
        // back in the menu after a day: the room is still open, so don't join it twice
        runner = FindFirstObjectByType<NetworkRunner>();
        if (runner != null) statusText.text = $"In room: {roomName}";
    }
    // wired to the Join Room button
    public async void OnJoinRoomClicked()
    {
        if (runner != null) return;   // already connecting or connected

        statusText.text = "Connecting...";
        // a runner works only once, so every try creates a new one
        runner = new GameObject("NetworkRunner").AddComponent<NetworkRunner>();

        // joins the room, or creates it if nobody is there yet
        StartGameResult result = await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionName = roomName
        });

        if (!result.Ok)
        {
            statusText.text = $"Couldn't connect: {result.ShutdownReason}";
            if (runner != null) Destroy(runner.gameObject);
            runner = null;
            return;
        }

        statusText.text = $"In room: {roomName}";
        string playerName = GetPlayerName();
        // the name is set before the other players receive the object
        runner.Spawn(playerPrefab, onBeforeSpawned: (_, spawned) =>
            spawned.GetComponent<RoomPlayer>().PlayerName = playerName);
    }

    // the login name, or an automatic one for a guest
    private string GetPlayerName()
    {
        string username = ProgressSaver.CanSave ? AuthenticationService.Instance.PlayerInfo?.Username : null;
        return string.IsNullOrEmpty(username) ? $"Guest {Random.Range(100, 1000)}" : username;
    }
}