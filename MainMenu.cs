
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Exit()
    {
        Application.Quit();
        Debug.Log("Game Telah Keluar");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Genre");
    }

    public void History()
    {
        SceneManager.LoadScene("Achievement");

    }
    public void Dashboard()
    {
        SceneManager.LoadScene("Dashboard");
    }
}
