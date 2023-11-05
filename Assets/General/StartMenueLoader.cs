using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenueLoader : MonoBehaviour
{
    private void Start()
    {
        if (Time.frameCount < 100)
        {
            SceneManager.LoadScene("MenueScene");
        }
        Destroy(this);
    }
}
