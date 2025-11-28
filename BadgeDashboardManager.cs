using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class BadgeDashboardManager : MonoBehaviour
{
    [Header("Badge UI Elements")]
    public GameObject additionGoldBadge;
    public GameObject additionSilverBadge;
    public GameObject subtractionGoldBadge;
    public GameObject subtractionSilverBadge;
    public GameObject multiplicationGoldBadge;
    public GameObject multiplicationSilverBadge;
    public GameObject divisionGoldBadge;
    public GameObject divisionSilverBadge;
    public GameObject shapesGoldBadge;
    public GameObject shapesSilverBadge;

    private string historyFilePath => Application.persistentDataPath + "/quiz_history.json";

    void Start()
    {
        Debug.Log("PATH: " + Application.persistentDataPath);
        ShowEarnedBadges();
    }

    void ShowEarnedBadges()
    {
        if (!File.Exists(historyFilePath)) return;

        string json = File.ReadAllText(historyFilePath);
        QuizHistory history = JsonUtility.FromJson<QuizHistory>(json);

        bool addGold = false, addSilver = false;
        bool subGold = false, subSilver = false;
        bool mulGold = false, mulSilver = false;
        bool divGold = false, divSilver = false;
        bool shapeGold = false, shapeSilver = false;

        foreach (QuizAttempt attempt in history.attempts)
        {
            switch (attempt.quizType)
            {
                case "Addition":
                    if (attempt.badgeEarned == "Gold Badge") addGold = true;
                    if (attempt.badgeEarned == "Silver Badge") addSilver = true;
                    break;
                case "Subtraction":
                    if (attempt.badgeEarned == "Gold Badge") subGold = true;
                    if (attempt.badgeEarned == "Silver Badge") subSilver = true;
                    break;
                case "Multiplication":
                    if (attempt.badgeEarned == "Gold Badge") mulGold = true;
                    if (attempt.badgeEarned == "Silver Badge") mulSilver = true;
                    break;
                case "Division":
                    if (attempt.badgeEarned == "Gold Badge") divGold = true;
                    if (attempt.badgeEarned == "Silver Badge") divSilver = true;
                    break;
                case "Shapes":
                    if (attempt.badgeEarned == "Gold Badge") shapeGold = true;
                    if (attempt.badgeEarned == "Silver Badge") shapeSilver = true;
                    break;
            }
        }

        if (addGold && additionGoldBadge != null) additionGoldBadge.SetActive(true);
        if (addSilver && additionSilverBadge != null) additionSilverBadge.SetActive(true);
        if (subGold && subtractionGoldBadge != null) subtractionGoldBadge.SetActive(true);
        if (subSilver && subtractionSilverBadge != null) subtractionSilverBadge.SetActive(true);
        if (mulGold && multiplicationGoldBadge != null) multiplicationGoldBadge.SetActive(true);
        if (mulSilver && multiplicationSilverBadge != null) multiplicationSilverBadge.SetActive(true);
        if (divGold && divisionGoldBadge != null) divisionGoldBadge.SetActive(true);
        if (divSilver && divisionSilverBadge != null) divisionSilverBadge.SetActive(true);
        if (shapeGold && shapesGoldBadge != null) shapesGoldBadge.SetActive(true);
        if (shapeSilver && shapesSilverBadge != null) shapesSilverBadge.SetActive(true);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
