using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI scoreText;
    public Button newGameButton;
    public Button continueButton;
    public Button logoutButton;
    public Button quitButton;

    private void OnEnable()
    {
        if (logoutButton != null)
        {
            logoutButton.onClick.RemoveAllListeners();
        }
        if (logoutButton != null)
        {
            logoutButton.onClick.AddListener(Logout);
        }
        RefreshUI();
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.OnLogoutEvent += RefreshUI;
        }
    }

    /*private void OnDisable()
    {
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.OnLogoutEvent -= RefreshUI;
        }
    }*/


    void Update()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (AuthManager.Instance == null || CloudSaveManager.Instance == null) return;

        if (AuthManager.Instance.CurrentUser == null)
        {
            continueButton.gameObject.SetActive(false);
            levelText.gameObject.SetActive(false);
            scoreText.gameObject.SetActive(false);
            return;
        }

        int lvl = CloudSaveManager.Instance.currentLevel;
        levelText.text = "Level: " + lvl;
        scoreText.text = "Score: " + CloudSaveManager.Instance.score;

        continueButton.gameObject.SetActive(lvl > 0);
        levelText.gameObject.SetActive(lvl > 0);
        scoreText.gameObject.SetActive(lvl > 0);
    }

    public async void NewGame()
    {
        string uid = AuthManager.Instance.CurrentUser.UserId;
        CloudSaveManager.Instance.currentLevel = 1;
        CloudSaveManager.Instance.score = 0;
        await CloudSaveManager.Instance.SaveUserData(uid);
        SceneManager.LoadScene("Level 1");
    }

    public void ContinueGame()
    {
        int lvl = CloudSaveManager.Instance.currentLevel;
        if (lvl > 0)
            SceneManager.LoadScene("Level " + lvl);
    }

    public void Logout()
    {
        AuthManager.Instance.Logout();
        RefreshUI();
    }

    public async void QuitGame()
    {
        if (AuthManager.Instance.CurrentUser != null)
        {
            await CloudSaveManager.Instance.SaveUserData(AuthManager.Instance.CurrentUser.UserId);
        }
        Application.Quit();
    }
}
