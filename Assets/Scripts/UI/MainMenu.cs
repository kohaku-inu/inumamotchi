using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// the start menu: choose a level, start it, or quit
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameProgress progress;
    [SerializeField] private List<LevelConfig> levels = new();   // shown in this order
    [SerializeField] private TMP_Dropdown levelDropdown;
    [SerializeField] private string houseScene = "DayInHouse";
    [SerializeField] private GameObject exitButton;              // hidden in the browser: a web page can't quit

    void Start()
    {
        // fill the dropdown from the level assets, so a new level appears here by itself
        levelDropdown.ClearOptions();
        List<string> names = new();
        foreach (LevelConfig level in levels) names.Add(level.DisplayName);
        levelDropdown.AddOptions(names);

        if (Application.platform == RuntimePlatform.WebGLPlayer && exitButton != null)
            exitButton.SetActive(false);
    }

    // wired to the Start button
    public void OnStartClicked()
    {
        progress.SelectLevel(levels[levelDropdown.value]);
        SceneManager.LoadScene(houseScene);
    }

    // wired to the Exit button
    public void OnExitClicked()
    {
        Application.Quit();                                   // does nothing inside the Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;      // so the button also stops Play mode
#endif
    }
}