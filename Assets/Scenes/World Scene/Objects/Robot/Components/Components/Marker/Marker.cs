using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class Marker : RobotComponent
{
    public Marker() : base("Marker")
    {

    }


    public override Data[] executeMethod(string method, Data[] data)
    {
        switch (method)
        {
            case "Mark":
                Debug.Log("Mark");
                break;
        }
        return null;
    }
}