using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelExecuter : MonoBehaviour
{
    public static LevelExecuter Instance;
    public static int ACTIVE_TICK;
    public long ActiveTick;
    private RobotController[] m_robots;
    private RobotController m_levelRobot;
    private IEnumerator m_levelExecution;
    private IEnumerator m_ticker;
    public static bool m_running;
    public bool m_nextTick = false;
    public bool m_stopNextUpdate = false;
    public static bool WaitTicks(int startTick, int ticksToWait)
    {
        return (ACTIVE_TICK >= startTick + ticksToWait);
    }

    private double lastTick;

    private void Start()
    {
        Instance = this;
        Transform robots = GameObject.Find("Robots").transform;
        m_robots = new RobotController[robots.childCount];
        for (int i = 0; i < robots.childCount; i++)
        {
            m_robots[i] = robots.GetChild(i).GetComponent<RobotController>();
        }
        m_levelRobot = GameObject.Find("LevelRobot").GetComponent<RobotController>();
        lastTick = 0;
    }
    private void Update()
    {
        if (m_nextTick)
        {
            m_nextTick = false;
            ACTIVE_TICK++;
        }
        if(Time.realtimeSinceStartup - lastTick >= ProgrammExecuter.MsFromTicks(1))
        {
            if (AllWaiting())
            {
                ACTIVE_TICK++;
                lastTick = Time.realtimeSinceStartup;
            }
        }
        ActiveTick = ACTIVE_TICK;
        if (m_stopNextUpdate)
        {
            StopLevel();
            m_stopNextUpdate = false;
        }
    }
    public void StartLevel()
    {
        ProgrammExecuter.UpdateSecondsPerTick();
        foreach (RobotController robot in m_robots)
        {
            robot.InstantStopRobot();
        }
        m_levelRobot.InstantStopRobot();
        if(m_levelExecution != null)
        {
            StopCoroutine(m_levelExecution);
        }
        ACTIVE_TICK = 0;
        m_levelExecution = LevelExecution();
        m_running = true;
        StartCoroutine(m_levelExecution);
    }
    private IEnumerator LevelExecution()
    {
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Utils.world.Reset();
        Utils.console.Clear();
        foreach (RobotController robot in m_robots)
        {
            robot.ResetRobot();
        }
        GameObject.Find("WorldManager").GetComponent<WorldManager>().ResetWorld();
        m_levelRobot.ResetRobot();
        m_levelRobot.StartProgramm();
        yield return new WaitUntil(() => m_levelRobot.m_robot.m_executer.getState() == ProgrammState.Update);
        foreach(RobotController robot in m_robots)
        {
            robot.StartProgramm();
        }
        int lastTick = ACTIVE_TICK;
        bool hasProgramm = true;
        foreach (RobotController robot in m_robots)
        {
            if (!robot.m_robot.m_executer.hasProgramm())
            {
                hasProgramm = false;
                break;
            }
        }
        if (hasProgramm)
        {
            yield return new WaitUntil(() => WaitTicks(lastTick, 4));
        }
        yield return new WaitUntil(() => RobotsStopped());
        m_levelRobot.StopProgramm();
        yield return new WaitUntil(() => m_levelRobot.m_robot.m_executer.getState() == ProgrammState.Off);
        m_running = false;
    }
    private bool RobotsStopped()
    {
        foreach(RobotController robot in m_robots)
        {
            if (robot.m_robot.m_executer.getState() != ProgrammState.Off) return false;
        }
        return true;
    }
    public void StopLevel()
    {
        foreach (RobotController robot in m_robots)
        {
            robot.InstantStopRobot();
        }
        m_levelRobot.InstantStopRobot();
        if(m_levelExecution != null)
        {
            StopCoroutine(m_levelExecution);
        }
        m_running = false;
    }
    private bool AllWaiting()
    {
        if (!m_levelRobot.IsWaiting())
        {
            return false;
        }
        foreach (RobotController c in m_robots)
        {
            if (!c.IsWaiting())
            {
                return false;
            }
        }
        return true;
    }
}
