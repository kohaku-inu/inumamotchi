using System;
using System.Collections.Generic;
using TMPro;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.SceneManagement;

// the start menu: play as a guest, or sign in to save progress
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameProgress progress;
    [SerializeField] private string houseScene = "DayInHouse";
    [SerializeField] private GameObject exitButton;              // hidden in the browser: a web page can't quit

    [Header("Play")]
    [SerializeField] private LevelConfig playLevel;              // the level New Game starts (Tutorial for now)

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;               // shown first
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject devTestPanel;

    [Header("Account")]
    [SerializeField] private LoginPanel login;                   // tells this menu when a player signed in
    [SerializeField] private GameObject continueButton;          // signed in and has a save
    [SerializeField] private GameObject signInButton;            // shown to guests
    [SerializeField] private GameObject signOutButton;           // shown when signed in

    [Header("Dev Test")]
    [SerializeField] private List<LevelConfig> levels = new();   // shown in this order
    [SerializeField] private TMP_Dropdown levelDropdown;
    [SerializeField] private TMP_Dropdown moodDropdown;

    // in Awake, so the right panel and buttons show before any Start runs
    void Awake()
    {
        ShowOnly(mainPanel);

        // back from a day: still signed in, so show the signed-in buttons right away
        // (the cloud load started in Start only confirms them a moment later)
        ShowAccountButtons(signedIn: ProgressSaver.CanSave, hasSave: progress.DaysCompleted > 0);
    }

    void OnEnable() => login.SignedIn += OnSignedIn;
    void OnDisable() => login.SignedIn -= OnSignedIn;

    void Start()
    {
        // fill the level dropdown from the level assets, so a new level appears here by itself
        levelDropdown.ClearOptions();
        List<string> levelNames = new();
        foreach (LevelConfig level in levels) levelNames.Add(level.DisplayName);
        levelDropdown.AddOptions(levelNames);

        // fill the mood dropdown from the enum; option 0 is Auto (no override)
        moodDropdown.ClearOptions();
        List<string> moodNames = new() { "Auto" };
        moodNames.AddRange(Enum.GetNames(typeof(OwnerMood)));
        moodDropdown.AddOptions(moodNames);

        if (Application.platform == RuntimePlatform.WebGLPlayer && exitButton != null)
            exitButton.SetActive(false);

        // connect to the cloud in the background; a returning player is signed in again by itself
        login.Initialize();
    }

    private void OnSignedIn(bool hasSave)
    {
        ShowAccountButtons(signedIn: true, hasSave: hasSave);
        ShowOnly(mainPanel);
    }

    // wired to the Continue button: the next day of the last saved level
    public void OnContinueClicked()
    {
        LevelConfig saved = levels.Find(level => level.name == progress.SavedLevelName);
        StartDay(saved != null ? saved : playLevel, null, devTest: false);
    }

    // wired to the New Game button: start over from the Tutorial
    // signed in: the old save is replaced at the end of the first day; guest: nothing is saved
    public void OnPlayClicked()
    {
        progress.ResetAll();
        StartDay(playLevel, null, devTest: false);
    }

    // wired to the Sign In button on the main panel
    public void OnOpenLoginClicked() => ShowOnly(loginPanel);

    // wired to the Dev Test button
    public void OnDevTestClicked() => ShowOnly(devTestPanel);

    // wired to both Back buttons (Dev Test panel and login panel)
    public void OnBackClicked() => ShowOnly(mainPanel);

    // wired to the Start Test button
    public void OnStartTestClicked()
    {
        // option 0 is Auto, so option i is enum value i - 1 (enum values count from 0 in written order)
        OwnerMood? mood = moodDropdown.value == 0 ? (OwnerMood?)null : (OwnerMood)(moodDropdown.value - 1);
        StartDay(levels[levelDropdown.value], mood, devTest: true);
    }

    // wired to the Sign Out button: back to guest
    public void OnSignOutClicked()
    {
        AuthenticationService.Instance.SignOut(true);   // true: forget this player on this computer
        progress.ResetAll();                            // the next guest doesn't start with this player's values
        ShowAccountButtons(signedIn: false, hasSave: false);
    }

    // wired to the Exit button
    public void OnExitClicked()
    {
        Application.Quit();                                   // does nothing inside the Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;      // so the button also stops Play mode
#endif
    }

    private void StartDay(LevelConfig level, OwnerMood? mood, bool devTest)
    {
        progress.SelectLevel(level);
        progress.SelectMood(mood);
        progress.SetDevTest(devTest);
        SceneManager.LoadScene(houseScene);
    }

    private void ShowAccountButtons(bool signedIn, bool hasSave)
    {
        continueButton.SetActive(signedIn && hasSave);
        signInButton.SetActive(!signedIn);
        signOutButton.SetActive(signedIn);
    }

    private void ShowOnly(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        loginPanel.SetActive(panel == loginPanel);
        devTestPanel.SetActive(panel == devTestPanel);
    }
}