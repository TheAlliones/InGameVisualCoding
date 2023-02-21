using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class Robot : MonoBehaviour
{
    private ProgrammExecuter m_executer;
    public ComponentManager m_cmanager;
    public string m_savedProgramm = "";
    public string m_name;
    public int m_direction = 0;

    public void Start()
    {
        m_executer = new ProgrammExecuter(this);
        m_cmanager = GetComponentInChildren<ComponentManager>();
        m_name = "Robot";
    }

    public ProgrammState getState()
    {
        return m_executer.getState();
    }
    public void setProgramm(Programm programm)
    {
        m_executer.setProgramm(programm);
    }
    public void StartProgramm()
    {
        m_executer.Start();
    }
    public void StopProgramm()
    {
        m_executer.Stop();
    }
    public void Move(int directionX, int directionY)
    {
        switch (directionX)
        {
            case 1:
                transform.position = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
                break;
            case -1:
                transform.position = new Vector3(transform.position.x, transform.position.y - 1, transform.position.z);
                break;
        }
        switch (directionY)
        {
            case 1:
                transform.position = new Vector3(transform.position.x + 1, transform.position.y, transform.position.z);
                break;
            case -1:
                transform.position = new Vector3(transform.position.x - 1, transform.position.y, transform.position.z);
                break;
        }
    }
}
