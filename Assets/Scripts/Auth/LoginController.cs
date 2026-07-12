using System;
using System.Threading.Tasks;
using Firebase.Auth;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginController : MonoBehaviour
{
    [SerializeField] Button googleSignInButton;
    [SerializeField] TextMeshProUGUI statusText;
    [SerializeField] string loadingSceneName = "Loading";

    private FirebaseAuthService _authService;
    private AuthApiClient _authApiClient;

    private async void Start()
    {
        googleSignInButton.gameObject.SetActive(false);
        _authService = new FirebaseAuthService();
        _authApiClient = new AuthApiClient(new ApiConnection());

        SetStatus("Starting up...");
        if (!await _authService.InitializeAsync())
        {
            SetStatus("Could not initialize Firebase.");
            return;
        }

        // Returning user with a cached Firebase session: skip the button entirely.
        if (_authService.HasCachedUser && await TryExchangeTokenAsync())
            return;

        SetStatus(string.Empty);
        googleSignInButton.gameObject.SetActive(true);
    }

    public async void OnGoogleSignInPressed()
    {
        googleSignInButton.interactable = false;
        SetStatus("Signing in with Google...");

        try
        {
            FirebaseUser user = await _authService.SignInWithGoogleAsync();
            if (user == null || !await TryExchangeTokenAsync())
                googleSignInButton.interactable = true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Google sign-in failed: {e.Message}");
            SetStatus("Sign-in failed or was cancelled.");
            googleSignInButton.interactable = true;
        }
    }

    private async Task<bool> TryExchangeTokenAsync()
    {
        SetStatus("Signing in...");

        string idToken = await _authService.GetIdTokenAsync();
        AuthResponseDTO response = await _authApiClient.AuthenticateWithGoogle(idToken);
        if (response == null || string.IsNullOrEmpty(response.Token))
        {
            SetStatus("Could not reach the server.");
            return false;
        }

        FirebaseUser user = _authService.CurrentUser;
        UserSession.Begin(response.Token, user.Email, user.DisplayName);
        SceneManager.LoadScene(loadingSceneName);
        return true;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}