using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class UltraSonicSensor : RobotComponent
{

    public UltraSonicSensor() : base("UltraSonicSensor")
    {
    }

    public override Data[] executeMethod(string method, Data[] data)
    {
        Vector2Int dir = new Vector2Int(0, 1);
        switch (Number.fromData(data[0]).getValue())
        {
            case 1:
                dir = new Vector2Int(1, 0);
                break;
            case 2:
                dir = new Vector2Int(0, -1);
                break;
            case 3:
                dir = new Vector2Int(-1, 0);
                break;
            case 4:
                dir = new Vector2Int((int)m_robot.transform.up.x, (int)m_robot.transform.up.y);
                break;
            case 5:
                dir = new Vector2Int((int)m_robot.transform.right.x, (int)m_robot.transform.right.y);
                break;
            case 6:
                dir = new Vector2Int((int)m_robot.transform.up.x*-1, (int)m_robot.transform.up.y * -1);
                break;
            case 7:
                dir = new Vector2Int((int)m_robot.transform.right.x * -1, (int)m_robot.transform.right.y * -1);
                break;
        }
        int i;
        for (i = 0; i < 50; i++)
        {
            int x = (int)m_robot.transform.position.x + dir.x * (i + 1);
            int y = (int)m_robot.transform.position.y + dir.y * (i + 1);
            if (!Utils.world.isFreeInForground(x, y))
            {
                break;
            }
        }
        Number number = new Number(i);
        return new Data[] { number };
    }
}
