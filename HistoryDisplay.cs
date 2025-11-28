using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;

public class HistoryDisplay : MonoBehaviour
{
    public Transform contentPanel;  // Assign this to your ScrollView Content
    public GameObject textPrefab;   // Assign a TMP_Text prefab in Inspector

    private string historyFilePath => Application.persistentDataPath + "/quiz_history.json";

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");  // Change to your actual menu scene name
    }

    void Start()
    {
        LoadAndDisplayHistory();
    }

    void LoadAndDisplayHistory()
    {
        if (!File.Exists(historyFilePath)) return;

        string json = File.ReadAllText(historyFilePath);
        QuizHistory history = JsonUtility.FromJson<QuizHistory>(json);

        foreach (QuizAttempt attempt in history.attempts)
        {
            GameObject entry = Instantiate(textPrefab, contentPanel);

            string badgeText = !string.IsNullOrEmpty(attempt.badgeEarned)
                ? $" ({attempt.badgeEarned})"
                : "";

            entry.GetComponent<TMP_Text>().text =
                $"| {attempt.quizType} | Score: {attempt.score} | {attempt.date}{badgeText} \n-------------------------------------------------------------------";
        }
    }
}
