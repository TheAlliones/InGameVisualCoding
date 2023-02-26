using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class WheelsComponent : RobotComponent
{
    public WheelsComponent() : base("Wheels")
    {

    }


    public override Data[] executeMethod(string method, Data[] data)
    {
        switch (method)
        {
            case "Forward":
                m_robot.MoveInDirection(1);
                break;
            case "Backward":
                m_robot.MoveInDirection(-1);
                break;
            case "TurnLeft":
                m_robot.Rotate(-1);
                break;
            case "TurnRight":
                m_robot.Rotate(1);
                break;
        }
        return null;
    }
}