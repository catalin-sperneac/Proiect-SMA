using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    public GameObject loginPanel;
    public GameObject mainMenuPanel;
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public TextMeshProUGUI statusText;

    private void Start()
    {
        AuthManager.Instance.OnLoginSuccess += ShowMainMenu;
        AuthManager.Instance.OnLogoutEvent += ShowLogin;

        if (AuthManager.Instance.CurrentUser != null)
        {
            ShowMainMenu();
            statusText.text = "Welcome back!";
        }
        else
        {
            ShowLogin();
        }
    }

    public async void Login()
    {
        statusText.text = "Logging in...";
        bool success = await AuthManager.Instance.Login(emailInput.text, passwordInput.text);
        statusText.text = success ? "Logged in!" : "Login failed.";
    }

    public async void Register()
    {
        statusText.text = "Registering...";
        bool success = await AuthManager.Instance.Register(emailInput.text, passwordInput.text);
        statusText.text = success ? "Registered!" : "Registration failed.";
    }

    private void ShowMainMenu()
    {
        loginPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private void ShowLogin()
    {
        loginPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.OnLoginSuccess -= ShowMainMenu;
            AuthManager.Instance.OnLogoutEvent -= ShowLogin;
        }
    }
}



