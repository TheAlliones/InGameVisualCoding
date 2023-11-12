using System.Collections;
using System.Collections.Generic;
using System.Threading;
using VisualScripting;
using UnityEngine;
using System.Linq;
using System.Security.Permissions;

public class ProgrammExecuter
{
    private static float s_secondsPerTick = 0.5f;
    private static float s_newSecondsPerTick = 1f;
    private Programm m_programm;
    private bool m_stopped;
    public bool m_running;
    private ProgrammState m_state = ProgrammState.Off;
    public Robot m_robot;
    private Thread m_mainLoop;
    private bool m_isLevelRobot;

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
        m_isLevelRobot = (m_robot.m_components.Length > 0) && (m_robot.m_components[0] == "Level");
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
        m_mainLoop = new Thread(MainLoop);
        m_mainLoop.Start();
    }
    private void MainLoop()
    {
        m_state = ProgrammState.Start;
        {
            int lastTick = LevelExecuter.ACTIVE_TICK;
            m_programm.m_isWaiting = true;
            while(!LevelExecuter.WaitTicks(lastTick, 1));
            m_programm.m_isWaiting = false;
        }
       
        if (m_programm.ExistsEvent("OnStart"))
        {
            m_programm.ExecuteEvent("OnStart");
            while (!m_programm.isEventFinished("OnStart"));
            if (!m_programm.hasWaited())
            {
                int lastTick = LevelExecuter.ACTIVE_TICK;
                m_programm.m_isWaiting = true;
                while (!LevelExecuter.WaitTicks(lastTick, 1));
                m_programm.m_isWaiting = false;
            }

        }
        else
        {
            int lastTick = LevelExecuter.ACTIVE_TICK;
            m_programm.m_isWaiting = true;
            while (!LevelExecuter.WaitTicks(lastTick, 1));
            m_programm.m_isWaiting = false;
        }
        m_state = ProgrammState.Update;
        while (!m_stopped)
        {
            if (m_programm.ExistsEvent("OnUpdate"))
            {
                m_programm.ExecuteEvent("OnUpdate");
                while (!m_programm.isEventFinished("OnUpdate"));
                if (!m_programm.hasWaited())
                {
                    int lastTick = LevelExecuter.ACTIVE_TICK;
                    m_programm.m_isWaiting = true;
                    while (!LevelExecuter.WaitTicks(lastTick, 1));
                    m_programm.m_isWaiting = false;
                }
            }
            else
            {
                int lastTick = LevelExecuter.ACTIVE_TICK;
                m_programm.m_isWaiting = true;
                while (!LevelExecuter.WaitTicks(lastTick, 1)) ;
                m_programm.m_isWaiting = false;
                if(!m_isLevelRobot)
                {
                    Stop();
                }
            }
            
        }
        if (m_programm.ExistsEvent("OnStop"))
        {
            int lastTick = LevelExecuter.ACTIVE_TICK;
            m_programm.m_isWaiting = true;
            while (!LevelExecuter.WaitTicks(lastTick, 1)) ;
            m_programm.m_isWaiting = false;
            m_programm.ExecuteEvent("OnStop");
            m_state = ProgrammState.Stop;
            while (!m_programm.isEventFinished("OnStop"));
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
    [SecurityPermissionAttribute(SecurityAction.Demand, ControlThread = true)]
    public void InstantStopProgramm()
    {
        if(m_mainLoop != null)
        {
            m_mainLoop.Abort();
        }
        Utils.monoBehaviour.StopAllCoroutines();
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
    public static void setSecPerTick(float newValue)
    {
        s_newSecondsPerTick = newValue;
    }
    public static float getSecPerTick()
    {
        return s_secondsPerTick;
    }
    public void resetProgramm()
    {
        if (m_programm != null)
        {
            m_programm.reset();
        }
    }
    public bool isWaiting()
    {
        if (getState() == ProgrammState.Off) return true;
        return m_programm.m_isWaiting;
    }
    public static void UpdateSecondsPerTick()
    {
        if (s_secondsPerTick != s_newSecondsPerTick)
        {
            s_secondsPerTick = s_newSecondsPerTick;
        }
    }
    public bool hasProgramm()
    {
        return m_programm != null;
    }
}
