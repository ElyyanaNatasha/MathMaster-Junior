using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShapeARScene : MonoBehaviour
{
    public void Cube()
    {
        SceneManager.LoadScene("TestAr");

    }

    public void Quiz()
    {
        SceneManager.LoadScene("ShapeQuiz");

    }

    public void Back()
    {
        SceneManager.LoadScene("Genre"); // make sure this matches your scene name
    }
}
