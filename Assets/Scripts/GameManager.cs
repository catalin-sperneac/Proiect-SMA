using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameTitle;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject player;
    private int score;
    public int temporaryScore = 0;
    private int level;
    private bool isGameActive = true;
    private bool isMenuActive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quitButton.onClick.AddListener(QuitGame);
        score = CloudSaveManager.Instance.score;
        level = CloudSaveManager.Instance.currentLevel; 
        gameTitle.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(true);
        levelText.gameObject.SetActive(true);
        menuButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        mainMenuButton.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + (score+temporaryScore);
        levelText.text = "Level: " + level;
        if (!isGameActive)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        if(player != null && player.transform.position.y < -20.0f)
        {
            menuButton.gameObject.SetActive(false);
            gameOverText.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
            CloudSaveManager.Instance.score = 0;
            isGameActive = false;
        }
    }

    public void Menu()
    {
        if(!isMenuActive)
        {
            isMenuActive = true;
            isGameActive = false;
            scoreText.gameObject.SetActive(false);
            levelText.gameObject.SetActive(false);
            gameTitle.gameObject.SetActive(true);
            quitButton.gameObject.SetActive(true);
            mainMenuButton.gameObject.SetActive(true);
        }
        else
        {
            isMenuActive = false;
            isGameActive = true;
            scoreText.gameObject.SetActive(true);
            levelText.gameObject.SetActive(true);
            gameTitle.gameObject.SetActive(false);
            quitButton.gameObject.SetActive(false);
            mainMenuButton.gameObject.SetActive(false);
        }
    }

    public async void RestartLevel()
    {
        if (AuthManager.Instance.CurrentUser != null)
        {
            await CloudSaveManager.Instance.SaveUserData(AuthManager.Instance.CurrentUser.UserId);
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public async void GoToMainMenu()
    {
        if (AuthManager.Instance.CurrentUser != null)
        {
            await CloudSaveManager.Instance.SaveUserData(AuthManager.Instance.CurrentUser.UserId);
        }
        SceneManager.LoadScene("Main Menu");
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
