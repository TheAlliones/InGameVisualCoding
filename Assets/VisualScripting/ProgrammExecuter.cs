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

    public void setProgramm(Programm programm)
    {
        m_programm = programm;
        if(m_programm != null)
        {
            m_programm.setExecutor(this);
        }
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
        m_programm.ExecuteFunction("OnStart");
    }


    public void Stop()
    {
        if (!m_running)
        {
            return;
        }
        m_stopped = true;
        m_running = false;
    }

  
    public static float MsFromTicks(int ticks)
    {
        return ticks * s_secondsPerTick;
    }
}
