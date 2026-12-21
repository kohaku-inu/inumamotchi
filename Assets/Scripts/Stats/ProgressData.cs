using System;

// what is saved to the cloud for each player; public fields so it can be turned into JSON
[Serializable]
public class ProgressData
{
    public int daysCompleted;
    public int trust;
    public DayOutcome lastDayOutcome;
    public string levelName;   // the LevelConfig asset's name, e.g. "Easy"
}