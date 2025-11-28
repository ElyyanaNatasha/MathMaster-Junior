using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;

public class MathProblemDarab : MonoBehaviour
{
    public void Back()
    {
        SceneManager.LoadScene("Start");
    }

    public TextMeshProUGUI firstNum;
    public TextMeshProUGUI secondNum;
    public TextMeshProUGUI answer1;
    public TextMeshProUGUI answer2;
    public TextMeshProUGUI rightOrWrong_Text;
    public TextMeshProUGUI scoreText;

    public List<int> easyMathList = new List<int>();

    private int firstNumberInProblem;
    private int secondNumberInProblem;
    private int answerOne;
    private int answerTwo;
    private int randomAnswerPlacement;

    private int questionCount = 0;
    public int questionLimit = 10;
    public int score = 0;
    private int currentAnswer;

    public Button answer1Button;
    public Button answer2Button;
    public Button restartButton;

    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip victorySound;
    public AudioClip loseSound;
    private AudioSource audioSource;

    [Header("Quiz Info")]
    [SerializeField] private string quizType = "Multiplication"; // 👈 Set the quiz type

    [Header("Badges")]
    public GameObject goldBadgeUI;
    public GameObject silverBadgeUI;
    public TextMeshProUGUI badgeMessage;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        score = 0;
        questionCount = 0;
        UpdateScoreUI();
        restartButton.gameObject.SetActive(false);
        DisplayMathProblem();
    }

    public void DisplayMathProblem()
    {
        if (questionCount >= questionLimit)
        {
            GameOver();
            return;
        }

        questionCount++;

        int index1 = Random.Range(0, easyMathList.Count);
        int index2 = Random.Range(0, easyMathList.Count);

        firstNumberInProblem = easyMathList[index1];
        secondNumberInProblem = easyMathList[index2];

        answerOne = firstNumberInProblem * secondNumberInProblem;

        int offset = Random.Range(1, 5);
        answerTwo = (Random.Range(0, 2) == 0) ? answerOne + offset : answerOne - offset;
        if (answerTwo == answerOne) answerTwo += 1;

        firstNum.text = firstNumberInProblem.ToString();
        secondNum.text = secondNumberInProblem.ToString();

        randomAnswerPlacement = Random.Range(0, 2);
        if (randomAnswerPlacement == 0)
        {
            answer1.text = answerOne.ToString();
            answer2.text = answerTwo.ToString();
            currentAnswer = 0;
        }
        else
        {
            answer1.text = answerTwo.ToString();
            answer2.text = answerOne.ToString();
            currentAnswer = 1;
        }
    }

    public void ButtonAnswer1()
    {
        CheckAnswer(0);
    }

    public void ButtonAnswer2()
    {
        CheckAnswer(1);
    }

    private void CheckAnswer(int selectedAnswer)
    {
        if (selectedAnswer == currentAnswer)
        {
            score++;
            rightOrWrong_Text.color = Color.green;
            rightOrWrong_Text.text = "Correct!";
            if (audioSource != null && correctSound != null)
                audioSource.PlayOneShot(correctSound);
        }
        else
        {
            rightOrWrong_Text.color = Color.red;
            rightOrWrong_Text.text = "Try Again!";
            if (audioSource != null && wrongSound != null)
                audioSource.PlayOneShot(wrongSound);
        }

        rightOrWrong_Text.enabled = true;
        UpdateScoreUI();
        Invoke("TurnOffText", 1);
    }

    public void TurnOffText()
    {
        if (rightOrWrong_Text != null)
            rightOrWrong_Text.enabled = false;

        DisplayMathProblem();
    }

    public void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    private void GameOver()
    {


        string badgeMessage = "";
        goldBadgeUI.SetActive(false);
        silverBadgeUI.SetActive(false);

        if (score >= 9)
        {
            badgeMessage = "You Get Gold Badge!";
            goldBadgeUI.SetActive(true);
        }
        else if (score >= 7)
        {
            badgeMessage = "You Get Silver Badge!";
            silverBadgeUI.SetActive(true);
        }
        else
        {
            badgeMessage = "Good Luck Next Time!";
        }

        if (rightOrWrong_Text != null)
        {
            rightOrWrong_Text.enabled = true;
            rightOrWrong_Text.color = Color.yellow;
            rightOrWrong_Text.text = "Game Over!\n" + badgeMessage;
        }

        SaveQuizAttempt();
    }


    public void RestartGame()
    {
        score = 0;
        questionCount = 0;
        UpdateScoreUI();
        rightOrWrong_Text.enabled = false;

        answer1Button.interactable = true;
        answer2Button.interactable = true;
        restartButton.gameObject.SetActive(false);

        DisplayMathProblem();
    }

    // ========== ✅ SAVE ATTEMPT ==========
    private string historyFilePath => Application.persistentDataPath + "/quiz_history.json";

    private void SaveQuizAttempt()
    {
        QuizHistory history = LoadHistory();

        string badge = "";
        if (score >= 9) badge = "Gold Badge";
        else if (score >= 7) badge = "Silver Badge";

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

        return new QuizHistory(); // Empty if none
    }
}
