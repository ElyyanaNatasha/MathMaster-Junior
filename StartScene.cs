using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems; // ✅ Needed to access EventSystem

public class StartScene : MonoBehaviour
{
    void Start()
    {
        // ✅ Clear selected button to avoid accidental "re-click"
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void Back()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Genre");
    }

    public void Tambah()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Tambah");
    }

    public void Tolak()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Tolak");
    }

    public void Darab()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Darab");
    }

    public void Bahagi()
    {
        AudioManager.instance.PlayClick();
        SceneManager.LoadScene("Bahagi");
    }
}
