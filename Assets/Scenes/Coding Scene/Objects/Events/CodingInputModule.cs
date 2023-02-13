using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CodingInputModule : StandaloneInputModule
{
    public void Update()
    {
        GameObject g = GetCurrentFocusedGameObject();
        Utils.overUI = false;
        if(g != null)
        {
            if (g.name == "UI Settings")
            {
                Utils.overUI = true;
            }
        }
    }
}
