using System;
using UnityEngine;

/// Values that must survive scene changes, stored in an ASSET (not in a scene object).
/// Any script in any scene that holds a reference to this asset reads and writes the same data.
[CreateAssetMenu(fileName = "GameProgress", menuName = "Inumamotchi/Game Progress")]
public class GameProgress : ScriptableObject
{
    [NonSerialized] private LevelConfig selectedLevel;
    [SerializeField] private int daysCompleted;
    [SerializeField] private int trust;
    [SerializeField] private DayOutcome lastDayOutcome;

    // Read-only from outside: other scripts must use the methods below to change values
    public int DaysCompleted => daysCompleted;
    public int Trust => trust;
    public DayOutcome LastDayOutcome => lastDayOutcome;
    public event Action<int> TrustChanged;
    public LevelConfig SelectedLevel => selectedLevel;
    public void SelectLevel(LevelConfig level) => selectedLevel = level;
    // null = no Dev Test choice, so the game decides the mood (step 6)
    [NonSerialized] private OwnerMood? moodOverride;
    public OwnerMood? MoodOverride => moodOverride;
    public void SelectMood(OwnerMood? mood) => moodOverride = mood;
    // the level of the last saved day, so Continue can start it again
    [NonSerialized] private string savedLevelName = "";
    public string SavedLevelName => savedLevelName;

    // true while a Dev Test day runs, so it never overwrites the player's real save
    [NonSerialized] private bool isDevTest;
    public bool IsDevTest => isDevTest;
    public void SetDevTest(bool value) => isDevTest = value;

    // a copy of the values that go to the cloud
    public ProgressData ToData() => new()
    {
        daysCompleted = daysCompleted,
        trust = trust,
        lastDayOutcome = lastDayOutcome,
        levelName = selectedLevel != null ? selectedLevel.name : ""
    };

    // put the values loaded from the cloud back in
    public void LoadFrom(ProgressData data)
    {
        daysCompleted = data.daysCompleted;
        trust = data.trust;
        lastDayOutcome = data.lastDayOutcome;
        savedLevelName = data.levelName;
        TrustChanged?.Invoke(trust);
    }

    public void AddTrust(int amount)
    {
        trust += amount;
        TrustChanged?.Invoke(trust);
    }
    public void CompleteDay(DayOutcome outcome)
    {
        daysCompleted++;
        lastDayOutcome = outcome;
        if (selectedLevel != null) savedLevelName = selectedLevel.name;   // Continue knows the level right away
    }
    // Right-click the asset's component header in the Inspector -> "Reset values"
    [ContextMenu("Reset values")]
    public void ResetAll()
    {
        daysCompleted = 0;
        trust = 0;
        TrustChanged?.Invoke(trust);
        lastDayOutcome = DayOutcome.Warm;
        savedLevelName = "";
    }
}
