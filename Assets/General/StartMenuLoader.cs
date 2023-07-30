using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuLoader : MonoBehaviour
{
    private void Start()
    {
        if (Time.frameCount < 100)
        {
            SceneManager.LoadScene("MenuScene");
        }
        Destroy(this);
    }
}
