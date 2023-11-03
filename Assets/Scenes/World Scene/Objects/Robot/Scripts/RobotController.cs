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
        GameObject.Find("WorldManager").GetComponent<WorldManager>().SwitchToCodingScene(m_robot,true);
    }
    public void InstantStopRobot()
    {
        m_robot.m_executer.InstantStopProgramm();
    }
    public void ResetRobot()
    {
        m_robot.ResetRobot();
    }
    public void StartProgramm()
    {
        m_robot.m_executer.Start();
    }
    public void StopProgramm()
    {
        m_robot.m_executer.Stop();
    }
    public bool IsWaiting()
    {
        return m_robot.m_executer.isWaiting();
    }
}
