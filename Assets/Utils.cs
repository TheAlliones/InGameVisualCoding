
using System;
using UnityEngine;

class Utils
{
    public static ConsoleController console;
    public static bool overUI;
    public static MonoBehaviour monoBehaviour;
    public static World world;
    public static bool movable = true;

    public static string getTime()
    {
        DateTime time = System.DateTime.Now;
        return "[" + time.Hour + ":" + time.Minute + ":" + time.Second + "]";
    }
    public static Vector3 GetMousePos()
    {
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        mousePos.z = 1;
        return mousePos;
    }
}
