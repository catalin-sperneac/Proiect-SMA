using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using Firebase.Database;
using Firebase.Extensions;

public class LeaderboardManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leaderboardText;

    private DatabaseReference leaderboardRef;
    private readonly List<int> scores = new();

    void Start()
    {
        ForceRefresh();
    }

    private void Awake()
    {
        leaderboardRef = FirebaseDatabase.DefaultInstance
            .RootReference
            .Child("leaderboard");
    }

    private void OnEnable()
    {
        leaderboardRef.ValueChanged += OnLeaderboardChanged;
    }

    private void OnDisable()
    {
        leaderboardRef.ValueChanged -= OnLeaderboardChanged;
    }

    private void ForceRefresh()
    {
        leaderboardRef.GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.Result == null || !task.Result.Exists)
            {
                leaderboardText.text = "Top 5 Leaderboard\n";
                return;
            }

            scores.Clear();

            foreach (var child in task.Result.Children)
            {
                if (int.TryParse(child.Value.ToString(), out int score))
                {
                    scores.Add(score);
                }
            }

            scores.Sort((a, b) => b.CompareTo(a));

            int count = Mathf.Min(5, scores.Count);

            leaderboardText.text = $"Top {count} Leaderboard\n\n";

            for (int i = 0; i < count; i++)
            {
                leaderboardText.text += $"{i + 1} - {scores[i]}\n";
            }
        });
    }

    private void OnLeaderboardChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }

        scores.Clear();

        if (args.Snapshot.Exists)
        {
            foreach (var child in args.Snapshot.Children)
            {
                if (int.TryParse(child.Value.ToString(), out int score))
                {
                    scores.Add(score);
                }
            }
        }

        scores.Sort((a, b) => b.CompareTo(a));

        int count = Mathf.Min(5, scores.Count);

        leaderboardText.text = $"Top {count} Leaderboard\n\n";

        for (int i = 0; i < count; i++)
        {
            leaderboardText.text += $"{i + 1} - {scores[i]}\n";
        }
    }
}


