using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase.Database;

public class CloudSaveManager : MonoBehaviour
{
    public static CloudSaveManager Instance { get; private set; }
    private DatabaseReference dbRef;

    public int currentLevel = 0;
    public int score = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void InitializeDatabase()
    {
        if (dbRef != null) return;
        dbRef = FirebaseDatabase.DefaultInstance.RootReference;
        Debug.Log("Database initialized.");
    }

    public async Task LoadUserData(string userId)
    {
        if (string.IsNullOrEmpty(userId)) return;

        var snap = await dbRef.Child("users").Child(userId).GetValueAsync();
        if (!snap.Exists)
        {
            ResetUserData();
            return;
        }

        var data = JsonUtility.FromJson<UserData>(snap.GetRawJsonValue());
        currentLevel = data.level;
        score = data.score;
        Debug.Log($"Loaded user data: Level {currentLevel}, Score {score}");
    }

    public async Task SaveUserData(string userId)
    {
        if (string.IsNullOrEmpty(userId)) return;

        var data = new UserData { level = currentLevel, score = score };
        string json = JsonUtility.ToJson(data);
        await dbRef.Child("users").Child(userId).SetRawJsonValueAsync(json);
        Debug.Log($"Saved user data: Level {currentLevel}, Score {score}");
    }

    public void ResetUserData()
    {
        currentLevel = 0;
        score = 0;
    }

    [Serializable]
    public class UserData
    {
        public int level;
        public int score;
    }
}


