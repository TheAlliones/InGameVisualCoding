using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class OmniDirectionalWheelsComponent : RobotComponent
{
    public OmniDirectionalWheelsComponent():base("OmniDirectionalWheels")
    {

    }

    public override Data[] executeMethod(string method)
    {
        Debug.Log(method);
        return null;
    }
}
