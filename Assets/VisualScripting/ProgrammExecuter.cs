using System.Collections;
using System.Collections.Generic;
using System.Threading;
using VisualScripting;
using UnityEngine;

public class ProgrammExecuter
{
    static float s_secondsPerTick = 1;
    private Programm m_programm;
    private MonoBehaviour m_cM;
    public int m_leftToExecute;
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
        m_leftToExecute = 0;
        m_cM = GameObject.Find("Robots").GetComponent<RobotManager>();
        m_programm.ExecuteFunction("OnStart");
        m_cM.StartCoroutine(loopUpdate());

    }

    public void Stop()
    {
        if (!m_running)
        {
            return;
        }
        m_stopped = true;
    }

    IEnumerator loopUpdate()
    {
        if(m_leftToExecute == 0)
        {
            yield return new WaitForSeconds(MsFromTicks(1));
        }
        else
        {
            yield return new WaitUntil(() => m_leftToExecute == 0);
        }
        m_programm.ExecuteFunction("OnUpdate");
        
        if (!m_stopped)
        {
            m_cM.StartCoroutine(loopUpdate());
        }
        else
        {
            if (m_leftToExecute == 0)
            {
                yield return new WaitForSeconds(MsFromTicks(1));
            }
            else
            {
                yield return new WaitUntil(() => m_leftToExecute == 0);
            }
            m_programm.ExecuteFunction("OnStop");
            yield return new WaitUntil(() => m_leftToExecute == 0);
            m_running = false;
            m_stopped = false;
        }
    }

    public void modifyLeftToExecute(int value)
    {
        m_leftToExecute += value;
    }


    public static float MsFromTicks(int ticks)
    {
        return ticks * s_secondsPerTick;
    }
}
