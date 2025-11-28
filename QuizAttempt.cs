using System;
using System.Collections.Generic;

[System.Serializable]
public class QuizAttempt
{
    public int score;
    public string date;
    public string badgeEarned;  // "Gold Badge", "Silver Badge", or "None"
    public string quizType;     // "Shapes"
}

[System.Serializable]
public class QuizHistory
{
    public List<QuizAttempt> attempts = new List<QuizAttempt>();
}
