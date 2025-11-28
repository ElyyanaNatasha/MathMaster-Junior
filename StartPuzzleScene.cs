using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // ✅ Needed to access EventSystem

public class StartPuzzleScene : MonoBehaviour
{
    void Start()
    {
        // ✅ Prevent accidental re-clicks on scene load
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void Back()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Genre");
    }

    public void Easy()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("PuzzleEasy");
    }

    public void Medium()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("PuzzleMedium");
    }

    public void Hard()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("PuzzleHard");
    }
}
