using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using Firebase.Database;

public class LevelComplete : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private async void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (FindObjectsByType<CoinPickup>(FindObjectsSortMode.None).Length == 0)
        {
            CloudSaveManager.Instance.score += gameManager.temporaryScore;
            gameManager.temporaryScore = 0;
            CloudSaveManager.Instance.currentLevel++;

            var user = AuthManager.Instance?.CurrentUser;

            if (CloudSaveManager.Instance.currentLevel > 5)
            {
                if (user != null)
                {
                    string uid = AuthManager.Instance.CurrentUser.UserId;
                    var leaderboardRef = FirebaseDatabase.DefaultInstance
                        .RootReference
                        .Child("leaderboard")
                        .Child(uid);
                    var snapshot = await leaderboardRef.GetValueAsync();
                    int previousScore = 0;
                    if (snapshot.Exists)
                    {
                        int.TryParse(snapshot.Value.ToString(), out previousScore);
                    }
                    if (CloudSaveManager.Instance.score >= previousScore)
                    {
                        await leaderboardRef.SetValueAsync(CloudSaveManager.Instance.score);
                    }
                }

                CloudSaveManager.Instance.ResetUserData();
                if (user != null)
                    await CloudSaveManager.Instance.SaveUserData(user.UserId);

                SceneManager.LoadScene("Main Menu");
            }
            else
            {
                if (user != null)
                    await CloudSaveManager.Instance.SaveUserData(user.UserId);

                SceneManager.LoadScene("Level " + CloudSaveManager.Instance.currentLevel);
            }
        }
    }
}

