# Inumamotchi 犬守っち — Multiplayer (Assignment 9)

*Every good boy knows how to take care of his human!*

A live online leaderboard, built with **Photon Fusion 2**. Players join the same room, each one plays the day in their own house, and everyone sees how the others are doing.

- [**Play in the browser** ](https://kohaku-inu.itch.io/inumamotchi-multiplayer)
- **Code:** branch [`inu-multiplayer`](GITHUB_BRANCH_LINK), scripts in [`Assets/Scripts/Multiplayer`](../Assets/Scripts/Multiplayer)
- [Main README](../README.md)

---

## Type of interaction: competitive

Players compete over who earns the most Trust. With equal Trust, the player who reached it first is ranked higher, so finishing tasks faster matters.

**Why this type.** The dog and its owner are a private relationship, so a second player inside the house would break the core of the game. A shared board adds other players without changing the day itself: the house, the tasks and the owner stay the same.

**Why a separate branch.** The final game is planned as single-player, and its design has no score and no competition between players ([dramatic elements](dramatic-elements.md)). The multiplayer version lives in its own branch, so the main game keeps that design.

---

## How to play together

1. Open the game on two devices, or in two browser windows side by side.
2. Click **Join Room** in both. The status shows the room's name, and the list shows who is in it. Signing in is optional: a guest gets an automatic name, such as *Guest 878*.
3. Click **New Game**. The board appears in the top right corner of the house and updates while playing.
4. To leave, return to the main menu and click **Leave Room**.

A hidden browser tab may be paused by the browser, so two separate windows work better than two tabs.

| Before joining | In the room |
| --- | --- |
| ![Main menu with the Join Room button](images/multiplayer/before_join_room.png) | ![Two players listed in the room](images/multiplayer/update_new_player_entered.png) |

| The day starts | The board while playing |
| --- | --- |
| ![Both players on the first task](images/multiplayer/During_game_room_board.png) | ![One player finished the day, the other is on Breakfast](images/multiplayer/showing_updating_stats.png) |

### What the board shows

| Value | Meaning |
| --- | --- |
| Name | The username, or an automatic guest name |
| Trust | Trust earned since joining the room |
| Current task | For example `Breakfast 2/4`, `day finished`, or `in the menu` |

The Trust on the board keeps growing over several days and starts from 0 after leaving and joining again. The **Trust** label in the top left corner is separate: it belongs to the current game and starts from 0 in a New Game.

---

## How it works

The game uses Fusion's **Shared Mode**: the room runs in the Photon Cloud, and no player's computer acts as the host. Each player has authority over one network object, their own `RoomPlayer`, and Fusion copies its values to everyone else.

```mermaid
flowchart LR
    DayRunner -. "DayStarted, TaskStarted, TaskEnded" .-> RoomDayReporter
    GameProgress -. TrustChanged .-> RoomDayReporter
    RoomDayReporter -- writes --> RoomPlayer
    RoomPlayer <-- Photon Fusion --> Others["the copy in every other player's game"]
    RoomPlayer -- "joined, left, changed" --> RoomRoster
    RoomRoster -. Changed .-> RoomListLabel
```

Solid arrows are direct calls. Dotted arrows are event connections.

| File | Role |
| --- | --- |
| `RoomConnection.cs` | Joins and leaves the room, and creates this player's `RoomPlayer` |
| `RoomPlayer.cs` | One player's shared values, as `[Networked]` properties |
| `RoomDayReporter.cs` | In the house: copies the day's events into this player's `RoomPlayer` |
| `RoomRoster.cs` | A ScriptableObject with the players in the room, and a `Changed` event |
| `RoomListLabel.cs` | Sorts and shows the board, in the menu and in the house |

### Architecture decisions

**1. The game doesn't know about the network.**
`RoomDayReporter` listens to events that already existed in the single-player game.
*Alternative:* the tasks or `DayRunner` write to the network themselves.
*Why:* the only change in the existing scripts is two read-only properties in `DayRunner` (`TaskNumber`, `TaskCount`). Outside a room the reporter does nothing, so playing alone works as before.

**2. Each player loads their own scene.**
Fusion can load one shared scene for all the players, and this is not used here.
*Why:* every player has their own house and their own pace, and only the board's values are shared.

**3. The list of players is an asset.**
*Alternative:* a singleton or a static list.
*Why:* the menu and the house are different scenes, and both need the list. It is the same pattern as `GameProgress`.

### Edge cases

| Case | What happens |
| --- | --- |
| Next Day, or New Game while in the room | The Trust on the board continues from the same value |
| New Game while still connecting | The connection continues in the background, and the player joins the board during the day |
| Returning to the menu | The room stays open, and the menu shows **Leave Room** |
| A player leaves | Their name is removed from everyone's board |
| Playing without a room | The board is hidden |

---

## Testing

- **In Unity:** two players with the Multiplayer Play Mode package.
- **In the browser:** two windows on the same computer.
- **Online:** a laptop and a phone in the same room, through the itch.io page.

## Known limitations

- There is one room for everyone (`inu-lobby`), with up to 10 players (Fusion's default setting).
- The same user can be signed in on two devices at once. The board then shows the name twice, and the last device to finish a day overwrites the saved progress.
- The players in a room can play different levels, and a level with more tasks gives more Trust in a day.
