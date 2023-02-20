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

    public void Start()
    {
        m_executer = new ProgrammExecuter();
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
}
