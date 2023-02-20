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
        if(m_robot.getState() != ProgrammState.Off)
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
        m_robot.StartProgramm();
    }
    public void StopRobot()
    {
        m_robot.StopProgramm();
    }
}
