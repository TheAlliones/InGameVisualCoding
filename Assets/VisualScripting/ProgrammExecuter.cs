using System.Collections;
using System.Collections.Generic;
using System.Threading;
using VisualScripting;
using UnityEngine;

public class ProgrammExecuter
{
    static float s_secondsPerTick = 1;
    private Programm m_programm;
    private bool m_stopped;
    private bool m_running;
    private ProgrammState m_state = ProgrammState.Off;
    public Robot m_robot;

    public ProgrammExecuter(Robot r)
    {
        m_robot = r;
    }
    public void setProgramm(Programm programm)
    {
        m_programm = programm;
        if(m_programm != null)
        {
            m_programm.setExecutor(this);
        }
        m_state = ProgrammState.Off;
    }

    public void Start()
    {
        if (m_running)
        {
            return;
        }
        m_running = true;
        if (m_programm == null)
        {
            Utils.console.Log("ERROR", "Robot had no Programm to Execute");
            return;
        }
        Utils.monoBehaviour.StartCoroutine(MainLoop());
        
    }


    IEnumerator MainLoop()
    {
        m_programm.ExecuteEvent("OnStart");
        m_state = ProgrammState.Start;
        yield return new WaitUntil(() => m_programm.isFunctionFinished("OnStart"));
        if (!m_programm.hasWaited())
        {
            yield return new WaitForSeconds(MsFromTicks(1));
        }
        while (!m_stopped)
        {
            m_programm.ExecuteEvent("OnUpdate");
            m_state = ProgrammState.Update;
            yield return new WaitUntil(() => m_programm.isFunctionFinished("OnUpdate"));
            if (!m_programm.hasWaited())
            {
                yield return new WaitForSeconds(MsFromTicks(1));
            }
        }
        m_programm.ExecuteEvent("OnStop");
        m_state = ProgrammState.Stop;
        yield return new WaitUntil(() => m_programm.isFunctionFinished("OnStop"));
        if (!m_programm.hasWaited())
        {
            yield return new WaitForSeconds(MsFromTicks(1));
        }
        m_state = ProgrammState.Off;
        m_running = false;
        m_stopped = false;
    }


    public void Stop()
    {
        if (!m_running)
        {
            return;
        }
        m_stopped = true;
        m_state = ProgrammState.Stopped;
    }

  
    public static float MsFromTicks(int ticks)
    {
        return ticks * s_secondsPerTick;
    }

    public ProgrammState getState()
    {
        return m_state;
    }
}
