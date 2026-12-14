using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Questions 1-4: each test lets one bot play several days of one level and prints what it measured.
// All results also go to <project folder>/BotResults/bot_days.csv
public class BotPlaytests
{
    private const string HouseScene = "DayInHouse";
    private const int DaysPerRun = 10;
    private const float SpeedUp = 4f;         // the game runs 4x faster during the tests
    private const float TaskTimeout = 30f;    // game seconds before a bot gives up on a task
    private const float DayTimeout = 900f;    // game seconds before the test fails (a day that never ends)

    private static readonly List<DayRecord> allDays = new();
    private GameProgress progress;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        progress = LoadAsset<GameProgress>("Assets/Data/GameProgress.asset");
        progress.ResetAll();                  // the bots change Trust and Days, start from zero
        Time.timeScale = SpeedUp;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        Time.timeScale = 1f;
        progress.ResetAll();                  // don't leave the bots' Trust in your real save
        WriteCsv();
    }

    // ---------- The tests: one per bot and level ----------

    [UnityTest, Timeout(1800000)] public IEnumerator SimpleBot_Tutorial() => PlayDays(new SimpleBot(0.4f), "Tutorial");
    [UnityTest, Timeout(1800000)] public IEnumerator SimpleBot_Easy() => PlayDays(new SimpleBot(0.4f), "Easy");
    [UnityTest, Timeout(1800000)] public IEnumerator SimpleBot_Normal() => PlayDays(new SimpleBot(0.4f), "Normal");
    [UnityTest, Timeout(1800000)] public IEnumerator SimpleBot_Hard() => PlayDays(new SimpleBot(0.4f), "Hard");

    [UnityTest, Timeout(1800000)] public IEnumerator SmartBot_Tutorial() => PlayDays(new SmartBot(), "Tutorial");
    [UnityTest, Timeout(1800000)] public IEnumerator SmartBot_Easy() => PlayDays(new SmartBot(), "Easy");
    [UnityTest, Timeout(1800000)] public IEnumerator SmartBot_Normal() => PlayDays(new SmartBot(), "Normal");
    [UnityTest, Timeout(1800000)] public IEnumerator SmartBot_Hard() => PlayDays(new SmartBot(), "Hard");

    // ---------- One bot plays DaysPerRun days of one level ----------

    private IEnumerator PlayDays(HouseBot bot, string levelName)
    {
        Random.InitState(12345);              // same random choices every run, so results can be compared
        LevelConfig level = LoadAsset<LevelConfig>($"Assets/Data/Levels/{levelName}.asset");
        var days = new List<DayRecord>();

        for (int day = 1; day <= DaysPerRun; day++)
        {
            progress.SelectLevel(level);      // what the main menu does when you pick a level
            SceneManager.LoadScene(HouseScene);
            while (SceneManager.GetActiveScene().name != HouseScene) yield return null;
            yield return null;                // let every Start() run, so the first task has begun

            DayRunner runner = Object.FindFirstObjectByType<DayRunner>();
            DogController dog = Object.FindFirstObjectByType<DogController>();
            RestSpot rest = Object.FindFirstObjectByType<RestSpot>();
            Toy toy = Object.FindFirstObjectByType<Toy>(FindObjectsInactive.Include);   // hidden until Play
            Assert.IsNotNull(runner, "No DayRunner in the house scene");
            Assert.IsNotNull(dog, "No DogController in the house scene");
            Assert.IsNotNull(rest, "No RestSpot (sunbeam) in the house scene");

            var record = new DayRecord { bot = bot.Name, level = levelName, day = day };
            var recorder = new DayRecorder();
            recorder.Begin(runner, progress, toy, record);
            bot.StartDay(dog, rest.GetComponent<Hotspot>(), toy);

            // play until DayRunner finishes the day and loads the next scene
            float start = Time.time;
            while (SceneManager.GetActiveScene().name == HouseScene)
            {
                if (Time.time - start > DayTimeout)
                {
                    recorder.End();
                    Assert.Fail($"{bot.Name} on {levelName}: day {day} didn't end after {DayTimeout} game seconds");
                }
                bot.Tick(recorder.TasksEnded, TaskTimeout);
                yield return null;
            }

            recorder.End();
            record.stuck = bot.StuckCount;
            days.Add(record);
        }

        allDays.AddRange(days);
        Debug.Log(Summary(bot.Name, levelName, days));
        Assert.AreEqual(DaysPerRun, days.Count);
    }

    // ---------- Turning the numbers into answers ----------

    private static string Summary(string bot, string level, List<DayRecord> days)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"===== {bot} on {level}: {days.Count} days =====");

        // Q1: how many ignored tasks should make a day Quiet?
        sb.Append("Q1 ignored tasks per day: ");
        foreach (var group in days.GroupBy(d => d.ignored).OrderBy(g => g.Key))
            sb.Append($"[{group.Key} ignored: {group.Count()} days] ");
        sb.AppendLine();
        for (int threshold = 1; threshold <= 4; threshold++)
            sb.AppendLine($"    quietDayThreshold {threshold} -> {Percent(days, d => d.ignored >= threshold)} of days are Quiet");

        // Q2: how much trust per day?
        sb.AppendLine($"Q2 trust per day: average {days.Average(d => d.trustGained):F1}, " +
                      $"min {days.Min(d => d.trustGained)}, max {days.Max(d => d.trustGained)}");

        // Q3: which toy speed should count as a good catch?
        var catches = days.Where(d => d.catchSpeed >= 0).Select(d => d.catchSpeed).ToList();
        if (catches.Count == 0)
            sb.AppendLine("Q3 no catches (no Play task on this level, or Play was always skipped)");
        else
        {
            sb.AppendLine($"Q3 catch speed: average {catches.Average():F2}, min {catches.Min():F2}, max {catches.Max():F2} ({catches.Count} catches)");
            foreach (float candidate in new[] { 1f, 1.5f, 2f, 2.5f, 3f })
                sb.AppendLine($"    goodCatchSpeed {candidate} -> {catches.Count(s => s >= candidate) * 100 / catches.Count}% of catches get the bonus");
        }

        // Q4: how long is a day?
        sb.AppendLine($"Q4 day length: average {days.Average(d => d.duration):F0} game seconds " +
                      $"(min {days.Min(d => d.duration):F0}, max {days.Max(d => d.duration):F0})");

        sb.AppendLine($"Tasks the bot gave up on: {days.Sum(d => d.stuck)}");
        return sb.ToString();
    }

    private static string Percent(List<DayRecord> days, System.Func<DayRecord, bool> test) =>
        $"{days.Count(test) * 100 / days.Count}%";

    private static void WriteCsv()
    {
        if (allDays.Count == 0) return;
        string folder = Path.Combine(Application.dataPath, "..", "BotResults");   // next to Assets, not inside it
        Directory.CreateDirectory(folder);

        var sb = new StringBuilder("bot,level,day,completed,ignored,trustGained,catchSpeed,duration,stuck\n");
        foreach (DayRecord d in allDays)
            sb.AppendLine($"{d.bot},{d.level},{d.day},{d.completed},{d.ignored},{d.trustGained},{d.catchSpeed:F2},{d.duration:F1},{d.stuck}");

        string path = Path.Combine(folder, "bot_days.csv");
        File.WriteAllText(path, sb.ToString());
        Debug.Log($"Bot results saved to {Path.GetFullPath(path)}");
    }

    private static T LoadAsset<T>(string path) where T : Object
    {
#if UNITY_EDITOR
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        Assert.IsNotNull(asset, $"Couldn't find {path}");
        return asset;
#else
        Assert.Ignore("These playtests run only inside the Unity Editor");
        return null;
#endif
    }
}
