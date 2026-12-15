# Playtesting with bots (ex7)

This document covers parts B and C of ex7: the playtest questions, the two bots that play the game to answer them, what each test checks, and the results.

The file belongs in `Assets/Tests/PlayMode/`, next to the bot scripts, so the links below resolve on GitHub.

---

## 1. The questions (part B)

ex7 requires at least N+3 questions. The team has one member, so N = 1 and the minimum is 4. There are 5 questions. Each one is tied to a real parameter in the code, so every answer points to a concrete value to change in the Inspector.

| # | Question | Parameter it decides | Location |
|---|---|---|---|
| Q1 | How many ignored tasks should make a day "Quiet"? | `quietDayThreshold` (currently 2) | `DayRunner`, `LiveConfig` |
| Q2 | How much trust should a task give? | `trustReward` (1), `goodCatchBonus` (1) | `HotspotTask`, `PlayTask` |
| Q3 | What toy speed should count as a "good catch"? | `goodCatchSpeed` (1.5) | `PlayTask` |
| Q4 | How long does a day take at each level? | the dog's `speed` (3) and the number of tasks | `DogController`, `LevelConfig` |
| Q5 | How far can the dog keep from furniture and still reach every hotspot? | `clearance` (0.15) | `FloorGrid` |

Questions about the escalation ladder and the night stops are left out. Their settings exist in `LevelConfig`, but no code uses them yet, so there is nothing for a bot to measure.

---

## 2. The two bots (part C)

A bot is a simulated player. Every frame it looks at the house, finds the hotspot of the current task, and "clicks" it. The two bots represent a careless player and an attentive one. A parameter is well chosen when the two get **different** results.

| Bot | How it plays |
|---|---|
| **SimpleBot**, the careless player | Skips about 40% of the tasks by sending the dog to rest in the sunbeam, which ignores the task. When it does play a task, it clicks once and waits until the dog stops. With the toy, it clicks where the toy is and clicks again only after the dog arrives, so the toy has usually slowed down by then. |
| **SmartBot**, the attentive player | Never skips a task. With the toy, it keeps clicking it while the dog runs, so the dog follows the moving toy and catches it while it still rolls fast. |

Both bots share the base class [`HouseBot`](HouseBot.cs):

- [`Tick()`](HouseBot.cs#L35) runs once per frame. It detects when a new task starts, decides whether to skip it, and clicks.
- [`FindTaskHotspot()`](HouseBot.cs#L82) finds the active hotspot. The sunbeam is always active, so it is excluded.
- A click is [`hotspot.Interact(dog)`](HouseBot.cs#L77), the exact call `ClickInput` makes for a real mouse click. The bot plays the real game, not a copy of it.
- If a task takes longer than 30 game seconds (for example, the toy rolled somewhere the dog can't reach), the bot [gives up](HouseBot.cs#L51) and rests, and the result records the task as "stuck".

Each bot defines only two decisions:
- SimpleBot: [`DecideToSkip`](SimpleBot.cs#L15) (random, 40%) and [`WantsToClick`](SimpleBot.cs#L17) (only when the dog is idle).
- SmartBot: [`DecideToSkip`](SmartBot.cs#L8) (never) and [`WantsToClick`](SmartBot.cs#L10) (always for the toy, otherwise only when idle).

### One-way connection: the game doesn't know about the tests

ex7 requires that the game code never references the test code and isn't changed for it. The implementation meets this:

- **The bots act** only through public methods the game already had: `Hotspot.Interact` and `FloorGrid.FindPath`.
- **The bots measure** only by listening to events the game already raises. [`DayRecorder`](DayRecorder.cs#L43) subscribes to `DayRunner.TaskEnded`, `GameProgress.TrustChanged` and `Toy.TouchedByDog`, and [unsubscribes](DayRecorder.cs#L48) at the end of every day.
- **No game file was changed** for the tests. Deleting the `PlayMode` folder leaves the game building and running exactly the same.

There is no GameManager. The bots find the small components they need in the scene (`DayRunner`, `DogController`, `RestSpot`, `Toy`) and talk to each one directly.

---

## 3. What each test checks

The tests are under **Window → General → Test Runner → PlayMode**, in two groups.

### BotPlaytests: 8 tests (2 bots × 4 levels)

Each test, for example `SimpleBot_Easy`, runs [`PlayDays`](BotPlaytests.cs#L57):

1. Selects the level the same way the main menu does, with `progress.SelectLevel(level)`.
2. Loads the `DayInHouse` scene and lets the bot play a full day at 4× speed.
3. Waits until `DayRunner` finishes the day and loads the next scene.
4. Repeats for 10 days, then prints a [summary](BotPlaytests.cs#L108) and saves every day to [`BotResults/bot_days.csv`](BotPlaytests.cs#L147) in the project folder, next to `Assets`.

**A green check means** every one of the 10 days **ended on its own**: no task got stuck forever and no hotspot was impossible to reach. The level can be played from start to finish. If a day doesn't end within 900 game seconds, the test [fails](BotPlaytests.cs#L90) and names the bot, level and day.

**The numbers in the summary** are measurements, not pass/fail. They answer Q1–Q4 (section 4).

Random choices use a [fixed seed](BotPlaytests.cs#L59), so every run makes the same choices and runs can be compared after a parameter changes.

The tests [reset `GameProgress`](BotPlaytests.cs#L31) at the start and the end, because the bots add Trust and Days. Any real progress stored in that asset returns to 0.

### ClearanceTests: 1 test

[`LargestClearanceThatReachesEveryHotspot`](ClearanceTests.cs#L18) answers Q5.

**What clearance is:** when `FloorGrid` builds the grid, a square is blocked (red) if an obstacle lies within `clearance` distance of its center. It works as a "personal space bubble" around the dog's center point. A small bubble lets the dog walk right up to the furniture, with half its body overlapping it. A large bubble keeps the dog away but closes narrow gaps: a gap narrower than twice the clearance becomes fully blocked.

**What the test does:**
1. Loads the house and [tries each clearance](ClearanceTests.cs#L42) from 0.1 to 0.4.
2. For each value, rebuilds the grid and asks `FloorGrid.FindPath` for a path to every hotspot's StandPoint.
3. Counts a hotspot as [reached](ClearanceTests.cs#L53) if the path ends close enough for the dog's circle to touch the StandPoint's trigger circle, the same moment the game treats as "the dog arrived".
4. Restores the original clearance.

`clearance` is private in `FloorGrid`, so the test reads and sets it through reflection ([`GetField`](ClearanceTests.cs#L30)) instead of changing the game code.

**A green check means** every hotspot is reachable with the **current** clearance. The test [fails](ClearanceTests.cs#L70) if furniture or a StandPoint is later moved so that a hotspot becomes unreachable, so it also guards against future layout mistakes.

---

## 4. Results

All 9 tests passed, and neither bot got stuck on any task.

**Key finding:** the house currently has only 5 tasks (Wake, Breakfast, Walk, Play, Bedtime). Easy, Normal and Hard ask for tasks that don't exist yet (Dinner, LunchNudge, Guard, FetchPost, DeskBreak), so all three currently play the same 5-task day. SimpleBot's results are identical on all three. The levels can only be compared once the missing tasks exist.

### Q1: how many ignored tasks should make a day Quiet?

Share of days that would be Quiet at each threshold (5-task days):

| `quietDayThreshold` | SimpleBot | SmartBot |
|---|---|---|
| 1 | 90% | 0% |
| **2 (current)** | **80%** | 0% |
| 3 | 40% | 0% |
| 4 | 10% | 0% |

**Conclusion:** at 2, a careless player gets a Quiet day almost every day, which reads as punishment rather than a nudge. At **3**, it happens on about half the days, while the attentive player never gets one. That's a clear split. Hard will have 10 tasks, so the threshold should scale with the number of tasks (for example, as a share of the day) rather than stay one fixed number.

### Q2: how much trust per day?

| Level | SimpleBot | SmartBot |
|---|---|---|
| Tutorial | 2.1 | 4 |
| Easy / Normal / Hard | 3.0 | 5.8 – 6 |

**Conclusion:** the attentive player earns about twice as much, which is a fair gap. These numbers set the scale for a trust goal. For example, a goal of 30 takes about 5–6 days of attentive play and about 10 days of careless play.

### Q3: what toy speed should count as a good catch?

| `goodCatchSpeed` | SmartBot gets the bonus | SimpleBot gets the bonus |
|---|---|---|
| **1.5 (current)** | 28 of 30 catches (93%) | 9 of 9 (100%) |
| 3 | 12 of 30 (40%) | 6 of 9 (67%) |

Catch speeds ranged from 1.1 to 17.2 for SmartBot and from 1.8 to 6.7 for SimpleBot.

**Conclusion:** at 1.5, almost every catch earns the bonus, so it no longer works as a bonus. Raising the value doesn't fix it: at 3, the careless bot earns the bonus **more often** than the attentive one. The speed at the catch depends mostly on the **random throw direction** (toward the dog or away from it), not on how well the player plays. To reward skill, the bonus should measure something the player controls, such as how quickly the dog catches the toy after the throw.

### Q4: how long is a day?

| Level | SimpleBot | SmartBot |
|---|---|---|
| Tutorial | ~12 game seconds | ~11 |
| Easy / Normal / Hard | ~15 | ~14 |

**Conclusion:** the bots react instantly and the house is small, so a day is very short. A real player is slower, but the day's length will still have to come from features not built yet: the owner waiting before a task, thought bubbles, the missing tasks. The dog's speed isn't the factor that makes a day too long or too short.

### Q5: clearance

| Clearance | Result |
|---|---|
| 0.1 | all 5 hotspots reachable |
| **0.15 (current)** | **all 5 reachable** |
| 0.2 | owner unreachable |
| 0.25 | owner and bed unreachable |
| 0.3 – 0.4 | owner, bowl and bed unreachable |

**Conclusion:** 0.15 is the largest working value, so the current value is already the maximum. The owner's StandPoint is the tightest spot: it sits in the narrow gap between the bed, the nightstand and the basket, which closes first.

This also settles a visual bug: the dog's body overlapping the TV stand can't be fixed by raising clearance everywhere, because that would cut off the owner. The fix is per object: enlarge the TV stand's footprint on the side facing the room.

---

## 5. Limitations

- **The bots react instantly.** A real player hesitates, misses and explores, so Q4 in particular is a lower bound.
- **SimpleBot's 40% skip rate is an assumption** about what "careless" means. Changing it shifts the Q1 numbers, and real playtests should check it.
- **Physics isn't perfectly repeatable**, so catch speeds vary a little between runs even with the same seed. The overall pattern stays the same.
- **The levels are currently identical** (section 4). The tests should run again after the missing tasks and the escalation ladder are added.

## 6. How to run

1. Open **Window → General → Test Runner → PlayMode**.
2. Run **ClearanceTests** (a few seconds), or **Run All** (a few minutes).
3. Select a finished test. Its summary is at the bottom of the output pane, after the game's own log lines.
4. Every day of every run is also saved in `BotResults/bot_days.csv`. Rows from earlier runs in the same Unity session are included too.
