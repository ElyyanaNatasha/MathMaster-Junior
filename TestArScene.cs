using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestArScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void Back()
    {
        SceneManager.LoadScene("ShapeAr"); // make sure this matches your scene name
    }
}
