
using System;
using UnityEngine;

class Utils
{
    public static ConsoleController console;
    public static bool overUI;
    public static MonoBehaviour monoBehaviour;
    public static World world;


    public static string getTime()
    {
        DateTime time = System.DateTime.Now;
        return "[" + time.Hour + ":" + time.Minute + ":" + time.Second + "]";
    }
}
