# Inumamotchi 犬守っち – Part C: Human playtests

Assignment 8 · Dec 22, 2026 · @Irit

## Test process

Two testers played the browser build on 22 December 2026, alongside the developer, the team’s single member. Both testers already knew the idea of the game; one of them is a classmate from the course who is not part of the team. They were the only testers available for this round. Both found the idea appealing, and both pointed at the same gap: the game does not yet explain what is happening or react when a task is done.

| Player | Knew the idea | Device | What was played |
| --- | --- | --- | --- |
| Developer | Yes | PC browser and the Unity Editor | All four levels, many times during development, with an account and in Dev Test |
| Tester A | Yes | Phone browser | Signed up with an account; Tutorial through New Game, then other levels through Dev Test |
| Tester B | Yes | PC browser, in a window (not full screen) | Signed up with an account; Tutorial through New Game, then other levels through Dev Test |

**Build.** The current WebGL build on itch.io, with the login and cloud save from Part B.

**How the notes were collected.** Each tester played freely and wrote notes during and after play, as chat messages. The notes were then sorted under the playtest questions below.

## Playtest questions

Eleven questions guide this round. Q1–Q5 are the playtest questions from assignment 7, about numeric parameters that the bots measured. Q6–Q11 were added for the human playtests, because people can judge what bots cannot: whether the game is clear and feels responsive.

| # | Question | Source | Parameter or area |
| --- | --- | --- | --- |
| Q1 | How many ignored tasks should make a day Quiet? | Assignment 7 | `quietDayThreshold` (2) |
| Q2 | How much Trust should a task give? | Assignment 7 | `trustReward` (1), `goodCatchBonus` (1) |
| Q3 | What ball speed should count as a good catch? | Assignment 7 | `goodCatchSpeed` (1.5) |
| Q4 | How long does a day take at each level? | Assignment 7 | Dog speed (3), task count |
| Q5 | How far can the dog keep from furniture and still reach every task? | Assignment 7 | `clearance` (0.15) |
| Q6 | Is the goal of a day, and the order of its tasks, clear without explanation? | Added | Opening, tutorial, day structure |
| Q7 | Does the player get clear feedback when a task is done? | Added | Owner reaction, Trust, sound |
| Q8 | Do the thought-bubble pictures match the current task? | Added | `DogBubble` pictures |
| Q9 | Are the clickable spots, including the rest spot, easy to recognize? | Added | Glow outlines |
| Q10 | Does the game work on a phone and in a small browser window? | Added | Camera fit, on-screen text |
| Q11 | Is it clear what Trust and the owner’s mood are, and what changes them? | Added | Trust display, mood |

## Answers

The testers’ notes answer the six added questions; the five parameter questions from assignment 7 got no human answer, so the bot results stay the working answers for them. A dash means the tester did not comment on that question.

| # | Tester A | Tester B | Conclusion |
| --- | --- | --- | --- |
| Q1 | — | — | Not answered by people. The bot result from assignment 7 stands: a threshold of 3 fits better than 2. |
| Q2 | — | — | Not answered by people. |
| Q3 | — | — | Not answered by people. |
| Q4 | — | — | Not answered by people. |
| Q5 | — | — | Not answered by people. |
| Q6 | The game’s frame and flow should be clearer | Asked how many days the game has, and whether the first task every day is waking the owner | The testers did not read the structure of a day, and nothing says that the game has no set number of days. A short opening and a visible sense of the day’s progress are needed. |
| Q7 | No feedback for tasks | — | Every completed task needs a visible reaction: the owner reacting, and Trust rising. |
| Q8 | Asked why the dog goes to eat | The thoughts do not match the task: the dog always thinks of the toilet, and of food before going to sleep | The bubble still shows placeholder pictures. Each task needs its own picture, and the Breakfast clue should show that the point is getting the owner to eat. |
| Q9 | — | Suggested marking the sunbeam, so it is clear that clicking it rests the dog | The rest spot needs the same glow outline as the task items. |
| Q10 | Plays smoothly on the phone | In a browser window that is not full screen, the top-right corner (the event log) is cut off | Works on the phone. The event log is a developer tool: hide it for players, and check the camera fit in small windows. |
| Q11 | Unclear what is happening; Trust should be a bar that rises | Asked what changes the mood | Trust needs to be seen growing, as a bar that moves after every task. The mood system is not built yet; once it is, its causes must show through the owner’s behaviour and be introduced in the Tutorial. |

## Other notes and suggestions

Tester B also commented on scope and on features that are planned but not built yet.

- **Stamina.** Asked whether the dog will get tired, so that resting becomes necessary. The design already plans an Energy meter that does this; it is not in the build yet.
- **A simpler owner first.** Suggested an owner without animations to save time: lying in bed, then jumping straight to the kitchen or another spot, then back to bed.
- **Scope.** Noted that the full design cannot all be built in the time left, and that cutting corners and prioritizing is part of game development.
- **The idea.** Found the game’s idea appealing, and said a full game like this could be fun.

## Performance in Unity Cloud

Each player’s saved progress in Unity Cloud Save compares the developer with the testers. Only days played through New Game or Continue are saved; Dev Test days are never saved (Part B), so the testers’ Dev Test runs do not appear here.

| Player | Knew the idea | Days completed | Trust | Last day outcome |
| --- | --- | --- | --- | --- |
| Developer | Yes | 4 | 16 | 0 |
| Tester A | Yes | 11 | 44 | 0 |
| Tester B | Yes | 4 | 16 | 0 |    

  <img width="1337" height="651" alt="Screenshot 2026-12-22 133927" src="https://github.com/user-attachments/assets/034ca1ad-1dcf-4361-bc24-53e2d3ea3108" />


Open question: how much harder is the game for the testers, who know only the idea, than for the developer, who knows every task? The answer comes from the numbers above, read from the Unity Cloud dashboard (Cloud Save, player data, key `progress`).

## Improvements following the notes

Every note points to a change, and the first priority is clarity: feedback, clues and a visible Trust come before new features. The Status column tracks each change.

| Note | Change | Questions | Status |
| --- | --- | --- | --- |
| No feedback when a task is done | The owner reacts to each completed task, and a short “+1 Trust” appears | Q7 | Planned |
| Trust is unclear | A Trust bar that fills after each task, in place of the number | Q11 | Planned |
| The thoughts do not match the task | Each task gets its own clue picture and reaction picture in the thought bubble | Q8 | Planned |
| Unclear why the dog goes to eat | The Breakfast clue and reaction show the owner eating, so the point of the task is visible | Q8 | Planned |
| The rest spot is not recognizable | A glow outline on the sunbeam, like the task items | Q9 | Planned |
| The event log is cut off in a small window | Hide the event log in player builds, and check the camera fit in small windows | Q10 | Planned |
| The day’s structure is unclear | A short opening, and the day number shown at the start of each day | Q6 | Planned |
| Unclear what changes the mood | The mood shows in the owner’s pace and how much they eat, and the Tutorial introduces it | Q11 | Planned |
| Suggestion: a simpler owner | A first owner version that moves between spots without a walking animation | — | Under consideration |

## Conclusions

Both testers liked the idea, and the build ran smoothly on a phone, but they could not tell what the game wanted from them or whether a task had worked. The causes are all things the developer no longer notices: placeholder clue pictures, no reaction after a task, Trust shown only as a number, and a mood system that is not built yet.

The parameter questions from assignment 7 got no human answers. Players comment on what they understand and feel, not on values, so the bots remain the tool for tuning numbers, and human playtests are the tool for clarity.

The next build focuses on clarity before new features: task feedback, one clue picture per task, a Trust bar and a marked rest spot. After that build, the same two testers will play again to check whether the day reads clearly without explanation. Playtesting will continue with more players as they become available, including family members who had no time for this round.
