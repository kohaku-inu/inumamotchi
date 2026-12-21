using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

// sign in or sign up with a username and password, then load that player's progress
public class LoginPanel : MonoBehaviour
{
    [SerializeField] private GameProgress progress;
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_Text statusText;    // "Signing in...", errors

    // true = this player already has a save, so Continue can show
    public event Action<bool> SignedIn;

    // called by MainMenu when the menu opens, even while this panel is hidden
    public async void Initialize()
    {
        statusText.text = "Connecting...";
        try
        {
            // only the first time the menu opens; later the services are already running
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
                await UnityServices.InitializeAsync();
        }
        catch (Exception e)
        {
            statusText.text = "No connection. You can still play without saving.";
            Debug.LogException(e);
            return;
        }

        // back in the menu after a day: still signed in, so load the progress again
        if (AuthenticationService.Instance.IsSignedIn)
        {
            await FinishSignIn();
            return;
        }
        statusText.text = "";
    }

    // wired to the Sign In and Sign Up buttons
    public async void OnSignInClicked() => await TryAccount(signUp: false);
    public async void OnSignUpClicked() => await TryAccount(signUp: true);

    private async Task TryAccount(bool signUp)
    {
        // clicked before the connection finished
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            statusText.text = "Still connecting, try again in a moment.";
            return;
        }

        string username = usernameInput.text.Trim();
        string password = passwordInput.text;
        statusText.text = signUp ? "Creating account..." : "Signing in...";
        try
        {
            if (signUp) await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            else await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
        }
        catch (RequestFailedException e)   // wrong password, name taken, rules not met, no internet
        {
            statusText.text = e.Message;
            return;
        }
        await FinishSignIn();
    }

    private async Task FinishSignIn()
    {
        statusText.text = "Loading progress...";
        bool hasSave;
        try
        {
            hasSave = await ProgressSaver.LoadAsync(progress);
        }
        catch (Exception e)
        {
            statusText.text = "Couldn't load progress. Try again.";
            Debug.LogException(e);
            return;
        }
        if (!hasSave) progress.ResetAll();   // a new player starts at zero, not with the last player's values
        statusText.text = "";
        SignedIn?.Invoke(hasSave);
    }
}