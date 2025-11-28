using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GenreScene : MonoBehaviour
{
    public void Quizz()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Start");
    }

    public void Puzzle()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("StartPuzzle");
    }

    public void ShapeAr()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("ShapeAR");
    }

    public void Back()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("MainMenu");
    }
}
