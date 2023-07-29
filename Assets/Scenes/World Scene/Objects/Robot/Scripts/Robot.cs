using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class Robot : MonoBehaviour
{
    public ProgrammExecuter m_executer;
    public ComponentManager m_cmanager;
    public string m_savedProgramm = "";
    public string m_name;
    public int m_direction = 0; //0:North,1:East,2:South,3:West

    public string[] m_components;

    public Vector3Int m_startPos;

    public void Start()
    {
        m_executer = new ProgrammExecuter(this);
        m_cmanager = GetComponentInChildren<ComponentManager>();
        m_name = "Robot";
        m_components = new string[6];
        for(int i = 0; i < m_components.Length; i++)
        {
            m_components[i] = "None";
        }
    }


    public void ResetRobot()
    {
        m_executer.resetProgramm();
        transform.position = new Vector3(m_startPos.x, m_startPos.y, 0);
        while(m_direction != m_startPos.z) {
            Rotate(1);
        }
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
        if (!checkFree(-directionY, directionX))
        {
            Utils.console.Log(m_name, "Faild To Move!");
            return;
        }
        transform.position += new Vector3(-directionY, directionX,0);
    }
    public void MoveInDirection(int direction)
    {
        Vector3 addVf = transform.up * direction;
        Vector3Int addV = new Vector3Int((int)addVf.x, (int)addVf.y,0);

        if (!checkFree(addV.x, addV.y))
        {
            Utils.console.Log(m_name, "Faild To Move!");
            return;
        }
        transform.position += addV;
    }
    public void Rotate(int direction)
    {
        m_direction += direction;
        if(m_direction < 0)
        {
            m_direction = 3;
        }
        if (m_direction > 3)
        {
            m_direction = 0;
        }
        transform.Rotate(new Vector3(0, 0, 90 * direction*-1));
    }
    private bool checkFree(int changeX, int changeY)
    {
        int x = (int)(transform.position.x + changeX);
        int y = (int)(transform.position.y + changeY);
        return Utils.world.isFreeInForground(x, y);
    }
    public void setStartPos(Vector3Int start)
    {
        m_startPos = start;
    }

}
