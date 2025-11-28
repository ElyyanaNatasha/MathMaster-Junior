using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public class QuizManager : MonoBehaviour
{
    public List<QuestionAndAnswer> QnA;
    public GameObject[] options;
    public int currentQuestion;

    public TextMeshProUGUI QuestionTxt;
    public Image QuestionImage;

    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;

    public float timePerQuestion = 10f;
    private float currentTime;
    private bool timerRunning = false;

    private int score = 0;
    private bool answered = false;

    [Header("Quiz Info")]
    [SerializeField] private string quizType = "Shapes";

    [Header("Sound Effects")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    private AudioSource audioSource;

    void Start()
    {
        score = 0;
        UpdateScoreText();
        audioSource = GetComponent<AudioSource>();
        generateQuestion();
    }

    void Update()
    {
        if (timerRunning)
        {
            currentTime -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Ceil(currentTime).ToString();

            if (currentTime <= 0)
            {
                timerRunning = false;
                if (!answered)
                {
                    wrong(); // Auto wrong if time out
                }
            }
        }
    }

    public void correct()
    {
        if (answered) return;
        answered = true;
        timerRunning = false;

        score++;
        UpdateScoreText();

        if (feedbackText != null)
        {
            feedbackText.text = "✅ Correct!";
            feedbackText.color = Color.green;
            feedbackText.gameObject.SetActive(true);
        }

        if (correctSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(correctSound);
        }

        StartCoroutine(NextQuestionAfterDelay());
    }

    public void wrong()
    {
        if (answered) return;
        answered = true;
        timerRunning = false;

        if (feedbackText != null)
        {
            feedbackText.text = "❌ Wrong!";
            feedbackText.color = Color.red;
            feedbackText.gameObject.SetActive(true);
        }

        if (wrongSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(wrongSound);
        }

        StartCoroutine(NextQuestionAfterDelay());
    }

    IEnumerator NextQuestionAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);

        if (QnA.Count > 0 && currentQuestion < QnA.Count)
        {
            QnA.RemoveAt(currentQuestion);
        }

        feedbackText.gameObject.SetActive(false);
        answered = false;
        generateQuestion();
    }

    void generateQuestion()
    {
        if (QnA.Count == 0)
        {
            QuestionTxt.text = "🎉 Quiz Completed!";
            QuestionImage.gameObject.SetActive(false);
            timerText.gameObject.SetActive(false);
            SaveQuizAttempt(); // ✅ Save when done
            return;
        }

        currentQuestion = Random.Range(0, QnA.Count);

        if (QuestionTxt != null)
            QuestionTxt.text = QnA[currentQuestion].Question;

        if (QuestionImage != null && QnA[currentQuestion].QuestionSprite != null)
        {
            QuestionImage.sprite = QnA[currentQuestion].QuestionSprite;
            QuestionImage.gameObject.SetActive(true);
        }
        else if (QuestionImage != null)
        {
            QuestionImage.gameObject.SetActive(false);
        }

        SetAnswer();

        currentTime = timePerQuestion;
        timerRunning = true;
    }

    void SetAnswer()
    {
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().isCorrect = false;

            Image img = options[i].transform.GetChild(0).GetComponent<Image>();
            TextMeshProUGUI txt = options[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>();

            if (QnA[currentQuestion].AnswerImages != null &&
                QnA[currentQuestion].AnswerImages.Length > i &&
                QnA[currentQuestion].AnswerImages[i] != null)
            {
                img.sprite = QnA[currentQuestion].AnswerImages[i];
                img.gameObject.SetActive(true);
            }
            else
            {
                img.gameObject.SetActive(false);
            }

            if (QnA[currentQuestion].Answers != null &&
                QnA[currentQuestion].Answers.Length > i &&
                !string.IsNullOrEmpty(QnA[currentQuestion].Answers[i]))
            {
                txt.text = QnA[currentQuestion].Answers[i];
                txt.gameObject.SetActive(true);
            }
            else
            {
                txt.gameObject.SetActive(false);
            }

            if (QnA[currentQuestion].CorrectAnswer == i)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;
            }
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // 🟡 JSON Save
    private string historyFilePath => Application.persistentDataPath + "/quiz_history.json";

    private void SaveQuizAttempt()
    {
        QuizHistory history = LoadHistory();

        string badge = "";
        if (score >= 8)
            badge = "Gold Badge";
        else if (score >= 5)
            badge = "Silver Badge";

        QuizAttempt newAttempt = new QuizAttempt
        {
            score = score,
            date = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            badgeEarned = badge,
            quizType = quizType
        };

        history.attempts.Add(newAttempt);

        string json = JsonUtility.ToJson(history, true);
        File.WriteAllText(historyFilePath, json);
    }

    private QuizHistory LoadHistory()
    {
        if (File.Exists(historyFilePath))
        {
            string json = File.ReadAllText(historyFilePath);
            return JsonUtility.FromJson<QuizHistory>(json);
        }

        return new QuizHistory(); // new empty history
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("ShapeAR"); // Change to your actual menu scene name
    }
}
