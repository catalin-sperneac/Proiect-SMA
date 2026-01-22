using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;

public class AuthManager : MonoBehaviour
{
    public static AuthManager Instance { get; private set; }
    public FirebaseUser CurrentUser { get; private set; }
    private FirebaseAuth auth;

    public event Action OnLoginSuccess;
    public event Action OnLogoutEvent;

    private async void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        var dep = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dep != DependencyStatus.Available)
        {
            Debug.LogError("Firebase not available.");
            return;
        }

        auth = FirebaseAuth.DefaultInstance;

        if (auth.CurrentUser != null)
            auth.SignOut();
        CurrentUser = null;

        if (CloudSaveManager.Instance == null)
        {
            new GameObject("CloudSaveManager").AddComponent<CloudSaveManager>();
        }

        CloudSaveManager.Instance.InitializeDatabase();

        if (auth.CurrentUser != null)
        {
            CurrentUser = auth.CurrentUser;
            await CloudSaveManager.Instance.LoadUserData(CurrentUser.UserId);
            OnLoginSuccess?.Invoke();
        }
    }

    public async Task<bool> Login(string email, string password)
    {
        try
        {
            var result = await auth.SignInWithEmailAndPasswordAsync(email, password);
            CurrentUser = result.User;
            await CloudSaveManager.Instance.LoadUserData(CurrentUser.UserId);
            OnLoginSuccess?.Invoke();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Login failed: " + e);
            return false;
        }
    }

    public async Task<bool> Register(string email, string password)
    {
        try
        {
            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            CurrentUser = result.User;
            CloudSaveManager.Instance.ResetUserData();
            await CloudSaveManager.Instance.SaveUserData(CurrentUser.UserId);
            OnLoginSuccess?.Invoke();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Registration failed: " + e);
            return false;
        }
    }

    public void Logout()
    {
        if (auth != null)
            auth.SignOut();

        CurrentUser = null;
        CloudSaveManager.Instance.ResetUserData();
        OnLogoutEvent?.Invoke();
    }
}
