using Fusion;
using TMPro;
using Unity.Services.Authentication;
using UnityEngine;

// joins an online room, adds this player to it, and leaves it
public class RoomConnection : MonoBehaviour
{
    [SerializeField] private RoomPlayer playerPrefab;
    [SerializeField] private string roomName = "inu-test";
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject joinButton;    // shown outside a room
    [SerializeField] private GameObject leaveButton;   // shown inside a room

    private NetworkRunner runner;   // Fusion's connection to the room

    void Start()
    {
        // back in the menu after a day: the room is still open, so don't join it twice
        runner = FindFirstObjectByType<NetworkRunner>();
        ShowRoomState(inRoom: runner != null);
    }

    // wired to the Join Room button
    public async void OnJoinRoomClicked()
    {
        if (runner != null) return;   // already connecting or connected

        joinButton.SetActive(false);
        statusText.text = "Connecting...";
        // a runner works only once, so every try creates a new one
        runner = new GameObject("NetworkRunner").AddComponent<NetworkRunner>();
        DontDestroyOnLoad(runner.gameObject);   // keep connecting even if the menu closes
        // joins the room, or creates it if nobody is there yet
        StartGameResult result = await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionName = roomName
        });

        if (!result.Ok)
        {
            if (runner != null) Destroy(runner.gameObject);
            runner = null;
            ShowRoomState(inRoom: false);
            if (this != null) statusText.text = $"Couldn't connect: {result.ShutdownReason}";
            return;
        }

        ShowRoomState(inRoom: true);
        string playerName = GetPlayerName();
        // the name is set before the other players receive the object
        runner.Spawn(playerPrefab, onBeforeSpawned: (_, spawned) =>
            spawned.GetComponent<RoomPlayer>().PlayerName = playerName);
    }

    // wired to the Leave Room button
    public async void OnLeaveRoomClicked()
    {
        if (runner == null) return;

        leaveButton.SetActive(false);
        statusText.text = "Leaving...";
        await runner.Shutdown();   // closes the connection and destroys the runner object
        runner = null;
        ShowRoomState(inRoom: false);
    }

    // only one of the two buttons shows at a time
    private void ShowRoomState(bool inRoom)
    {
        if (this == null) return;   // the menu closed while waiting, so there's nothing to show
        joinButton.SetActive(!inRoom);
        leaveButton.SetActive(inRoom);
        statusText.text = inRoom ? $"In room: {roomName}" : "";
    }

    // the login name, or an automatic one for a guest
    private string GetPlayerName()
    {
        string username = ProgressSaver.CanSave ? AuthenticationService.Instance.PlayerInfo?.Username : null;
        return string.IsNullOrEmpty(username) ? $"Guest {Random.Range(100, 1000)}" : username;
    }
}