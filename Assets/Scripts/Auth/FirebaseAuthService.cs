using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using UnityEngine;

public class FirebaseAuthService
{
    private FirebaseAuth _auth;

    public FirebaseUser CurrentUser => _auth?.CurrentUser;
    public bool HasCachedUser => CurrentUser != null;

    public async Task<bool> InitializeAsync()
    {
        FirebaseApp.LogLevel = LogLevel.Error;

        DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (status != DependencyStatus.Available)
        {
            Debug.LogError($"Firebase dependencies not available: {status}");
            return false;
        }

        _auth = FirebaseAuth.DefaultInstance;
        return true;
    }

    public async Task<FirebaseUser> SignInWithGoogleAsync()
    {
#if UNITY_EDITOR
        // Google's OAuth flow only runs on device; anonymous auth still yields a
        // Firebase ID token the backend can verify, so editor testing keeps working.
        Debug.LogWarning("Running in editor: using anonymous Firebase sign-in instead of Google.");
        AuthResult anonymousResult = await _auth.SignInAnonymouslyAsync();
        return anonymousResult.User;
#else
        var provider = new FederatedOAuthProvider();
        provider.SetProviderData(new FederatedOAuthProviderData
        {
            ProviderId = GoogleAuthProvider.ProviderId
        });

        AuthResult result = await _auth.SignInWithProviderAsync(provider);
        return result.User;
#endif
    }

    public Task<string> GetIdTokenAsync() => CurrentUser.TokenAsync(false);

    public void SignOut() => _auth?.SignOut();
}