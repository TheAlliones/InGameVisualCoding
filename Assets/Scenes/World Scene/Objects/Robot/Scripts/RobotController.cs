using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotController : MonoBehaviour
{
    public Robot m_robot;

    private void Start()
    {
        m_robot = GetComponent<Robot>();
    }

    private void OnMouseDown()
    {
        if (Utils.overUI)
        {
            return;
        }
        GameObject.Find("UserInterface").GetComponent<RobotInterfaceController>().OpenForRobot(this);
    }

    public void Code()
    {
        GameObject.Find("WorldManager").GetComponent<WorldManager>().SwitchToCodingScene(m_robot);
    }
    public void StartRobot()
    {
        Transform robots = GameObject.Find("Robots").transform;
        for (int i = 0; i < robots.childCount; i++)
        {
            if (robots.GetChild(i).GetComponent<Robot>().m_executer.m_running)
            {
                return;
            }
        }
        m_robot.ResetRobot();
        m_robot.StartProgramm();
    }
    public void StopRobot()
    {
        m_robot.StopProgramm();
    }
}
