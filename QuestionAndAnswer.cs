using UnityEngine;

[System.Serializable]
public class QuestionAndAnswer
{
    public string Question;
    public Sprite QuestionSprite;
    public string[] Answers;           // e.g., "Circle", "Square"
    public Sprite[] AnswerImages;      // e.g., circle.png, square.png
    public int CorrectAnswer;          // 0-based index
}
