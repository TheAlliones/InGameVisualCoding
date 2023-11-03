using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class OmniDirectionalWheelsComponent : RobotComponent
{
    public OmniDirectionalWheelsComponent():base("OmniDirectionalWheels")
    {

    }

    public override Data[] executeMethod(string method, Data[] data)
    {
        int xd = 0;
        int yd = 0;
        if (Boolean.fromData(data[0]).getValue()) { xd++; };
        if (Boolean.fromData(data[1]).getValue()) { xd--; };
        if (Boolean.fromData(data[2]).getValue()) { yd++; };
        if (Boolean.fromData(data[3]).getValue()) { yd--; };
        m_robot.Move(xd, yd);

        return null;
    }
}
