# Inumamotchi 犬守っち — Dynamic Elements (Assignment 8)

*Every good boy knows how to take care of his human!*

This document covers the dynamic elements of Inumamotchi (assignment 8, part A) and the login and save system (part B). It builds on:

- [Formal elements](formal-elements.md)
- [Level design: four difficulty levels](level-design-four-difficulty-levels.md)
- [Dramatic elements](dramatic-elements.md)
- [Main README](../README.md)

Status marks: **[built]** is in the current build, **[planned]** is designed but not built yet, *(placeholder)* is a number that still needs playtesting (part C).

---

## Part A — Dynamic components

### 1. Main characteristics of the objects

#### The dog (player character)

| Characteristic | Value | Status |
| --- | --- | --- |
| Walking speed | 3 world units per second (300 px/s at 100 px per unit) | [built] |
| Energy | Pool of 100, refilled every night | [planned] *(placeholder)* |
| Appetite | 0–100, refilled by Breakfast and Dinner | [planned] *(placeholder)* |
| Path finding | Own A* on a floor grid (cell ≈ 0.17 units), keeps 0.15 units from furniture | [built] |
| Thought bubble | Picture shown for 2 s, with 0.25 s fade in and fade out | [built] |

#### The owner (NPC)

| Characteristic | Value | Status |
| --- | --- | --- |
| Mood | A score of 0–100 carried between days, shown to the player only through body language | [planned] *(placeholder)* |
| Mood bands | Bright ≥ 80, Good 55–79, Drift 40–54, Low 30–39, Very low 20–29, Lowest < 20 | `OwnerMood` enum [built], score [planned] |
| Bad day | Mood below 40 at the start of the day (Low, Very low, Lowest) | [planned] |
| Ladder rungs needed on a bad day | Low 1, Very low 2, Lowest 3, capped by the level's escalation depth | [planned] |
| Appetite, Attention | Do not recover without the dog (formal elements §6) | [planned] |

#### Shared and system values

| Characteristic | Value | Status |
| --- | --- | --- |
| Trust | +1 per completed task, +1 bonus for a fast ball catch; never decreases | [built] |
| Live event multiplier | Trust ×2 during an active live event (remote JSON) | [built] |
| Quiet Day threshold | 2 or more ignored tasks make the day Quiet | [built] (remote-tunable) |
| Pause between tasks | 2.5 s (matches one bubble picture: 0.25 + 2 + 0.25 s) | [built] |
| Ball | Throw force 8, spin 3; a catch while the ball still moves faster than 1.5 units/s earns the bonus | [built] |

#### Task Energy costs *(placeholder)*

| Task | Energy | Why this cost |
| --- | --- | --- |
| Wake | 4 | One jump, short walk |
| Breakfast | 7 | Nudge plus a walk to the kitchen |
| Walk | 18 | The longest sequence: shoes, a whole second scene, lane changes |
| Lunch Nudge | 5 | Short nudge at the desk |
| Fetch Post | 5 | Pull and drag one letter |
| Desk Break | 5 | One timed paw |
| Guard | 7 | A run to the window plus a timed bark |
| Play | 12 | Fetch and chase with physics |
| Dinner | 7 | Same as Breakfast |
| Bedtime | 2 | Settle by the bed |
| Each ladder rung | 1 | Small, so a bad day costs more without punishing |
| Night stops, Floor and Crying events | 0 | Emotional moments never cost Energy |

#### How the numbers were set (balance)

**Energy per level.** The day's base cost is the sum of its tasks. The worst case adds every possible rung (tasks with a ladder × escalation depth × 1 Energy):

| Level | Base calculation | Base | Worst case | Left of 100 |
| --- | --- | --- | --- | --- |
| Tutorial | 4 + 7 + 18 + 2 | 31 | 31 (no ladders) | 69 |
| Easy | 31 + 12 (Play) + 7 (Dinner) | 50 | 50 + 3 × 1 = 53 | 47 |
| Normal | 50 + 5 (Lunch) + 7 (Guard) | 62 | 62 + 7 × 2 = 76 | 24 |
| Hard | 62 + 5 (Fetch Post) + 5 (Desk Break) | 72 | 72 + 9 × 3 = 99 | 1 |

The pool of 100 is set so that even Hard's worst day fits. The margin shrinks from 69 to 1, so higher levels feel fuller without ever becoming impossible. Energy at zero never blocks a rung; it only slows the dog (tonal boundary: no hard fail).

**Owner mood per day.** The owner's mood is a score from 0 to 100. Day 1 starts at 55 (Good). A proposed formula for the mood at the start of the next day:

```
next mood = mood + 2 × completed + 1 × timing hits − 4 × ignored − 12 + random(−5…+5)
heavy day: each morning, a 10% chance of −25 on top, whatever happened the day before
```

The constant −12 is the owner's inertia: without care, the mood slides down. The Tutorial does not change the mood, since it has no bad days. Example days:

| Day | Calculation | Change |
| --- | --- | --- |
| Easy, all 6 done, both timed presses hit | 12 + 2 − 12 | +2 (holds steady) |
| Normal, all 8 done, all 3 timed presses hit | 16 + 3 − 12 | +7 |
| Normal, 6 done, 2 ignored, 1 hit | 12 + 1 − 8 − 12 | −7 |
| Hard, all 10 done, all 4 timed presses hit | 20 + 4 − 12 | +12 |

Sequences from a start of 55, without the random part:

| Day | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Perfect Normal days (+7) | 55 Good | 62 Good | 69 Good | 76 Good | 83 **Bright** | 90 Bright | 97 Bright |
| Neglect on Normal (−7) | 55 Good | 48 **Drift** | 41 Drift | 34 **Low** | 27 Very low | 20 Very low | 13 **Lowest** |
| Recovery from 20 (+7) | 20 Very low | 27 Very low | 34 Low | 41 **Drift** | 48 Drift | 55 **Good** | 62 Good |

**Why the heavy day exists.** Without it, a perfect player would climb to Bright and stay there forever, since even the worst random roll still gives a perfect Normal day +2. That breaks a core design rule: bad days come back even for an attentive player, and there is no permanent cure (the formal elements list a *random low baseline* as one trigger for a breakdown). The heavy day brings setbacks back: from Bright 90 it drops to 65 (Good), and from Good 60 it drops to 35 (Low, a bad day). A perfect player then still meets bad days now and then, and recovers from them within a few days.

This matches the design: Bright Days need care over several days, neglect shows within two or three days, and setbacks keep returning while the bond keeps growing. All values are starting points for the playtests.

**Trust.** Trust only rises. A completed task gives +1. A landed ladder rung is planned to give less than a clean completion, so missing on purpose never pays.

---

### 2. Main locations of the objects

![House map with task locations](images/house-map.png)

| Mark | Location | Used by | Why it is there |
| --- | --- | --- | --- |
| 1 | Owner in bed | Wake | The day starts where the owner sleeps |
| 2 | Bowl by the fridge | Breakfast, Dinner | Food sits in the kitchen, far from the bed, so the first task already crosses the house |
| 3 | Leash hook and door | Walk | The way out of the house |
| 4 | Desk | Lunch Nudge, Desk Break | The owner's workplace, at the opposite corner from the bed |
| 5 | Kitchen window | Guard | An edge of the house, where something outside can appear |
| 6 | Red post box by the door | Fetch Post (Hard) | Next to the door, the link to the outside world |
| 7 | Rug at the foot of the bed | Play | Open floor, room for the ball to roll |
| 8 | Bed | Bedtime | The day ends where it started |
| R | Sunbeam on the floor | Rest | Away from every task, so resting is a deliberate detour |
| K, S, D | Kitchen, sofa, desk | Night stops on a bad day | The owner's restless night route |
| F | Open floor between the sofa and the dining table | Floor and Crying events | The only floor area large enough for an adult to lie down |
| d | Dining area | Dog's start | Central, so the first trip is not too long |

**Considerations for the map.**

- **One screen.** The whole house fits in one painted background, the dog's whole world. Only the Walk opens a second scene.
- **Distance creates rhythm.** The tasks alternate between far corners. On a Normal day the straight-line route (grey line on the map) is about 42 world units, around 14 seconds of walking at 3 units/s. The longest single trips are about 8 units (under 3 seconds), so no trip feels like a chore, and the walks between tasks give time to watch the owner.
- **Every task item is a separate sprite** with its own glow outline, an obstacle collider and a stand point in front of it on walkable floor, so the A* path always reaches it.
- **Edges for interruptions.** Guard (window) and Fetch Post (post box) sit at the house's edges, far from the desk where the owner spends the afternoon. An interruption pulls the dog across the room.
- **The rest spot is out of the way.** The sunbeam is in the far corner, so the player chooses to go there.

---

### 3. Main behaviors of objects and characters

#### The dog [built]

- Walks to any clicked floor point along an A* path around the furniture.
- Walks to the glowing item when it is clicked, stops at the item's stand point, turns to face it and performs the task's action (Jump, Nudge, Bark, Sit, Lie).
- Shows a thought bubble with a picture of the next target when a task starts, and a reaction picture when it is completed. Pictures wait in a queue, so they never overwrite each other.

#### The owner (NPC) [planned, next step]

The owner runs a **state machine**. A state changes only when the owner receives a **request**, and a request comes from one of two sources:

1. **The dog:** a task event, such as "Wake completed" → get up.
2. **The owner itself:** an internal timer or schedule. This is how the owner acts alone when a task is ignored (wakes late, skips dinner, goes to bed alone).

The current state decides whether to accept a request:

| Rule | Behavior |
| --- | --- |
| Good or Bright day | Accepts the dog's request at once |
| Bad day | Ignores the dog's request until the number of landed rungs reaches the mood band (1, 2 or 3) |
| Ignored task | The owner's own timer sends the request later, and the result is worse (eats less, no walk) |
| Mood sets pace | Lower mood → slower walking, slower shoes, more food left on the plate |
| Bright Day | Idle choices (stay at the desk, go to the sofa, look at the photos, call the dog) are picked by a small utility AI: each choice gets a score from mood, Trust and time of day plus a small random factor, and the highest score wins |
| Low-state events | On a bad day, one Floor and one Crying event are placed between tasks or at night. Any comfort action works, and Trust sets only the speed of recovery |

Main states: Asleep, Stirring, Sitting up, Walking to a spot, In the kitchen, Eating at the table, Putting on shoes, At the desk, On the sofa, Sitting on the bed edge, Lying on the floor, Crying, Calming. Short reactions (pets the dog, rolls over, throws the ball) are animations inside a state, not states of their own.

#### Other world elements

- **Guard event** [planned]: a sound and a marker at the window at a random moment after the Walk. It waits if a task is running.
- **Squirrel** [planned, Walk scene]: appears in another lane, and chasing it is optional.

#### Complex phenomena that emerge from the simple rules

- **The sawtooth.** Mood rises with care and falls with inertia, random noise and the occasional heavy day. Trust only rises. Together they make a rising sawtooth: bad stretches keep returning, but each recovery reaches a little higher (dramatic elements §7.1). No single rule describes this curve.
- **A bad stretch without a death spiral.** Ignored tasks lower the mood, a lower mood needs more rungs, and more rungs cost more Energy. On its own this loop would spiral down. Three simple caps stop it: rungs are capped by the level, Energy at zero never blocks, and the night has no ladders.
- **The owner seems to have a will of their own.** The owner's own timer, the utility AI on Bright Days and mood-based pace produce moments the player never triggered: the owner gets up alone, picks the sofa over the desk, or calls the dog. Players read these as personality.
- **Comedy from misreading.** The bubble shows the dog's reading, and the owner's reaction follows the owner's rules. When the two disagree (a "stop" pet drawn as a medal), a joke appears that no single script wrote.
- **Rest as a gamble.** Rest lowers the chance of later adverse events but costs time, and events are placed by probability. Two players with the same skill can get different days.

---

### 4. Economic system

#### Internal economy

There is no trading between characters. The economy is three currencies with fixed roles (dramatic elements §8):

| Currency | Earned by | Spent on | Rule |
| --- | --- | --- | --- |
| Energy | Sleep (full refill), Rest | Tasks and rungs (table in §1) | Daily budget |
| Appetite | Breakfast, Dinner | Drains through the day | Dog's and owner's are separate |
| Trust | Completed tasks, good catches, comfort attempts | Never spent | Long-term savings, never decreases |

The owner's mood acts as the "market": it sets how expensive the day is. On a bad day the same task costs more Energy, because of the rungs.

**How the prices were set.** Each task's Energy price is roughly proportional to the effort and time it takes: Walk (18) is the longest sequence and opens a second scene, Play (12) is an active physics mini-game, and Bedtime (2) is a single click. The rung price (1) is set so that even the worst Hard day (99) stays inside the pool of 100.

#### External economy [proposal]

From the market research: free to play, with in-app purchases that are **cosmetic only** and give no gameplay advantage.

| Product | Proposed price | Reasoning |
| --- | --- | --- |
| Single item (a dog collar, a rug) | $0.99 | The lowest tier, an impulse buy |
| Room theme bundle | $2.99 | Several items with one look |
| Seasonal pack (matches a live event) | $4.99 | Limited time, ties into the Live Ops events |

These prices are a starting proposal, not market data, and should be checked against comparable cozy mobile games before release. No product can buy Trust, Energy or a better owner mood, because that would break the core rule that care cannot be bought.

---

### 5. Information available to the player

| Information | How the player gets it | Status |
| --- | --- | --- |
| The whole house, the dog and the owner | Always on screen, in one view | [built] |
| The current task | A pulsing yellow outline around the task's item | [built] |
| What the dog wants to do | Picture in the thought bubble | [built] |
| Where to go for food | Scent trail from the dog to the bowl | [built] |
| Trust | Number in the top-left corner | [built] |
| Energy, Appetite | Meters that appear the first time they change | [planned] |
| Owner's mood | **Never shown as a number.** Read from body language: pace, shoes, food left on the plate, sleeping longer | [planned] |
| Rungs needed, event probabilities | Hidden | by design |
| How the day went | Warm or Quiet end screen, with no score | [built] |

**Viewpoint.** A fixed isometric 2D camera shows the whole house at once (`FitCameraToBackground` keeps it filling the screen at any size). The Walk is a side-scrolling view with lanes at different depths.

**Why this viewpoint.** The house is the dog's whole world, so seeing all of it at once matches the dog's perspective and lets the player watch the owner while walking elsewhere. The isometric angle gives depth and the warm, cozy look of the genre. Hiding the mood number keeps the core skill: reading the owner, not a meter.

---

### 6. Control method

| Question | Answer |
| --- | --- |
| Direct or indirect? | **Direct** for the dog: point and click to walk, click the glowing item to do the task. **Indirect** for the owner: the player never controls the owner, and can only influence them through the dog |
| Real time or turns? | **Real time, without time pressure.** The world runs continuously, but a task waits until the player gets to it, and nothing runs against the real clock |
| Walk scene | Real time; switch lanes by clicking a lane or with the up and down arrows |

**Why.** The game promises "no reflexes required" and is aimed at all ages and at mobile, so a single click is the whole control vocabulary. Indirect control over the owner is the theme itself: a dog cannot command a human, only nudge, wait and stay close.

---

### 7. Choices and strategies

**Choices during the game:**

- Complete the current task now, or rest in the sunbeam first.
- Aim for the timing bonus, or just complete the task.
- On the Walk: chase the squirrel or keep to the route; which lane to take around obstacles.
- During a Crying event: which comfort action to use (all of them work).
- At the end of the day: begin the next day, or stop.
- Which level to play (from the menu).

**Strategies.** There is no win state. The goal is rising Trust and a brighter owner over time. Three broad strategies:

| Strategy | Result |
| --- | --- |
| Attentive: complete every task, rest when it is useful | Warm days, rising mood, Bright Days |
| Rushing: complete every task as fast as possible, never rest | Mostly Warm days, but more adverse events later in the day [planned] |
| Neglect: ignore tasks or rest through them | Quiet days, Drift, more bad days; Trust stays where it is |

**Dominant strategy?** In the **current build**, yes: rushing is dominant, because resting only skips the current task (it counts as ignored) and has no benefit yet. The planned fix gives rest a real value: it restores Energy and lowers the chance of adverse events later in the day. Then rushing gains time but risks a harder evening, and the attentive mix becomes the best choice without being the only one.

**Dominated strategy?** Neglect is always worse in game terms (Quiet days, Drift). Some players will still choose it on purpose, to see how the owner reacts. The design keeps this safe: Trust never drops, and nothing is lost permanently.

**Comfort actions** have no dominant choice by design: every action works the same, and only Trust sets how fast the owner recovers. This keeps emotional moments free of optimization.

---

## Part B — Login and saving progress [built]

**Login.** The main menu opens as a guest, with no login needed to play. **Sign In** opens a login panel with a username and password (Unity Authentication):

- Username: 3–20 characters.
- Password: 8–30 characters, with at least one lowercase letter, one uppercase letter, a number and a symbol.

**Sign Up** creates a new account. **Sign Out** returns to guest. The player stays signed in when returning to the menu after a day.

**What is saved** (Unity Cloud Save, one key `progress` per player):

| Field | Meaning |
| --- | --- |
| `daysCompleted` | Number of days played |
| `trust` | Trust value |
| `lastDayOutcome` | Warm or Quiet |
| `levelName` | The level of the last day, for **Continue** |

**When it is saved.** Once per day, at the end of the day (a checkpoint). One in-game day is one play session, and the design already writes the owner's state forward at the end of each day (formal elements §5.8). Saving on every Trust change would mean a network call after almost every click, for no gain.

**What is not saved:**

- Guest days. Signing in is what makes progress persistent.
- Dev Test days, so testing never overwrites a real save.

**Continue** appears only for a signed-in player with a save, and starts the next day of the last saved level. **New Game** starts again from the Tutorial; the old save is replaced at the end of the first day.

**Failures.** A failed save is logged and never blocks the game; the next day end tries again. If the cloud cannot be reached at startup, the game can still be played as a guest.

**Code:**

| File | Role |
| --- | --- |
| `Scripts/Stats/ProgressData.cs` | The saved fields |
| `Scripts/Stats/ProgressSaver.cs` | Save and load through Cloud Save, no data of its own |
| `Scripts/UI/LoginPanel.cs` | Sign in, sign up, load the player's progress |
| `Scripts/UI/MainMenu.cs` | Panels, Continue, New Game, Dev Test, Sign Out |
| `Scripts/Day/DayRunner.cs` | Saves at the end of the day (`FinishDay`) |
| `Scripts/UI/DayEndScreen.cs` | Back to the main menu, still signed in |

- **Play in the browser:** [itch.io link]
- **Code:** [GitHub link]

## Part C — Playtesting
Playtesters outside the team. No external playtesters were available for this assignment: the developer works alone, and family members could not take part this week. To make up for this:

The game was played several times by the developer, with a separate username for each run, so each run's progress was saved and tracked in Unity Cloud.
The automated bot playtests from assignment 7 (SimpleBot and SmartBot, on all four levels) were run again on the new build, as a stand-in for players with different play styles.
The playtest questions from the previous assignment are ready, and the browser build with login is published on itch.io. The first external playtests will take place once players are available, and their results will be added to this document.