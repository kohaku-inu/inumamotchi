using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// The "Day complete" screen: shows the saved values and offers two choices.
public class DayEndScreen : MonoBehaviour
{
    [SerializeField] private GameProgress progress;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text trustText;          // optional: demo line for the assignment
    [SerializeField] private string nextDayScene = "DayInHouse";
    [SerializeField] private string menuScene = "MainMenu";

    [Header("One of these is shown, depending on how the day ended")]
    [SerializeField] private GameObject warmVersion;     // owner brighter, warm light
    [SerializeField] private GameObject quietVersion;    // house dim and quiet

    void Start()
    {

        title.text = $"Day {progress.DaysCompleted} complete";

        bool quiet = progress.LastDayOutcome == DayOutcome.Quiet;
        if (warmVersion != null) warmVersion.SetActive(!quiet);
        if (quietVersion != null) quietVersion.SetActive(quiet);

        if (trustText != null)
            trustText.text = $"Trust: {progress.Trust}";
    }

    // Wired to the "Begin next day" button's On Click event in the Inspector
    public void OnNextDayClicked()
    {
        SceneManager.LoadScene(nextDayScene);
    }

    // Wired to the "Exit" button
    // wired to the Main Menu button: back to the menu (the player stays signed in)
    public void OnMainMenuClicked()
    {
        SceneManager.LoadScene(menuScene);
    }
}
