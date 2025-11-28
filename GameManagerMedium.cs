using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManagerMedium : MonoBehaviour
{
    [System.Serializable]
    public class MathPair
    {
        public string question;
        public string answer;
        public string id;
    }

    [Header("Game Settings")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform cardGrid;
    [SerializeField] private int numberOfPairs = 5;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Audio")]
    [SerializeField] private AudioClip flipSound;
    private AudioSource audioSource;

    private List<MathPair> mathPairs;
    private CardMedium firstCard;
    private CardMedium secondCard;
    private bool canClick = true;
    private int score = 0;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        score = 0;
        UpdateScoreText();
        GenerateRandomMathPairs(numberOfPairs);
        GenerateCards();
    }

    public void RestartGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void Back()
    {
        SceneManager.LoadScene("StartPuzzle");
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void GenerateRandomMathPairs(int count)
    {
        mathPairs = new List<MathPair>();
        System.Random rnd = new System.Random();
        int generated = 0;

        while (generated < count)
        {
            int op = rnd.Next(4);
            int a, b;
            string question = "";
            string answer = "";

            switch (op)
            {
                case 0:
                    a = rnd.Next(1, 20);
                    b = rnd.Next(1, 20);
                    question = $"{a} + {b}";
                    answer = (a + b).ToString();
                    break;
                case 1:
                    a = rnd.Next(1, 20);
                    b = rnd.Next(1, a + 1);
                    question = $"{a} - {b}";
                    answer = (a - b).ToString();
                    break;
                case 2:
                    a = rnd.Next(1, 12);
                    b = rnd.Next(1, 12);
                    question = $"{a} × {b}";
                    answer = (a * b).ToString();
                    break;
                case 3:
                    b = rnd.Next(1, 12);
                    int prod = b * rnd.Next(1, 12);
                    a = prod;
                    question = $"{a} ÷ {b}";
                    answer = (a / b).ToString();
                    break;
            }

            bool duplicate = false;
            foreach (var pair in mathPairs)
            {
                if (pair.question == question || pair.answer == answer)
                {
                    duplicate = true;
                    break;
                }
            }

            if (!duplicate)
            {
                mathPairs.Add(new MathPair { question = question, answer = answer, id = "pair" + generated });
                generated++;
            }
        }
    }

    private void GenerateCards()
    {
        List<(string, string)> allCards = new List<(string, string)>();
        foreach (var pair in mathPairs)
        {
            allCards.Add((pair.question, pair.id));
            allCards.Add((pair.answer, pair.id));
        }

        Shuffle(allCards);

        foreach (var (text, id) in allCards)
        {
            GameObject cardObj = Instantiate(cardPrefab, cardGrid);
            CardMedium card = cardObj.GetComponent<CardMedium>();
            card.SetCard(text, id);
            card.gameManager = this;
        }
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int rand = Random.Range(i, list.Count);
            list[i] = list[rand];
            list[rand] = temp;
        }
    }

    public void CardClicked(CardMedium clickedCard)
    {
        if (!canClick || clickedCard == firstCard)
            return;

        // 🔊 Play flip sound
        if (audioSource != null && flipSound != null)
        {
            audioSource.PlayOneShot(flipSound);
        }

        if (firstCard == null)
        {
            firstCard = clickedCard;
        }
        else if (secondCard == null)
        {
            secondCard = clickedCard;
            canClick = false;
            StartCoroutine(CheckMatch());
        }
    }

    private IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(1f);

        if (firstCard.PairID == secondCard.PairID)
        {
            score += 10;
            UpdateScoreText();
        }
        else
        {
            firstCard.ResetCard();
            secondCard.ResetCard();
        }

        firstCard = null;
        secondCard = null;
        canClick = true;
    }
}
