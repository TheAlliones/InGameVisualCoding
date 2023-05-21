using System.Collections;
using System.Collections.Generic;
using System.Threading;
using VisualScripting;
using UnityEngine;

public class ProgrammExecuter
{
    private static float s_secondsPerTick = 1f;
    private Programm m_programm;
    private bool m_stopped;
    public bool m_running;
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
        if (m_programm == null)
        {
            Utils.console.Log("ERROR", "Robot had no Programm to Execute");
            return;
        }
        m_running = true;
        Utils.monoBehaviour.StartCoroutine(MainLoop());
    }


    IEnumerator MainLoop()
    {
        yield return new WaitForSeconds(MsFromTicks(2));
        if (m_programm.existsFucntion("OnStart"))
        {
            m_programm.ExecuteEvent("OnStart");
            m_state = ProgrammState.Start;
            yield return new WaitUntil(() => m_programm.isFunctionFinished("OnStart"));
            if (!m_programm.hasWaited())
            {
                yield return new WaitForSeconds(MsFromTicks(1));
            }
        }
        m_state = ProgrammState.Update;
        while (!m_stopped)
        {
            if (m_programm.existsFucntion("OnUpdate"))
            {
                m_programm.ExecuteEvent("OnUpdate");
                yield return new WaitUntil(() => m_programm.isFunctionFinished("OnUpdate"));
                if (!m_programm.hasWaited())
                {
                    yield return new WaitForSeconds(MsFromTicks(1));
                }
            }
            else
            {
                yield return new WaitForSeconds(MsFromTicks(1));
            }
            
        }
        if (m_programm.existsFucntion("OnStop"))
        {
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
        else
        {
            m_state = ProgrammState.Off;
            m_running = false;
            m_stopped = false;
        }
        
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

    public static void setSecPerTick(float newValue)
    {
        s_secondsPerTick = newValue;
    }
    public static float getSecPerTick()
    {
        return s_secondsPerTick;
    }

    public void resetProgramm()
    {
        if (m_programm != null)
        {
            m_programm.resetVariables();
        }
    }
}
