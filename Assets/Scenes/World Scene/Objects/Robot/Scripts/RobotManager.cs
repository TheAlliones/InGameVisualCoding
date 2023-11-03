using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotManager : MonoBehaviour
{
    public static RobotManager Instance;
    private void Start()
    {
        Instance = this;
        Utils.monoBehaviour = this;
    }

    public Robot[] FindRobotByTag(string tag)
    {
        List<Robot> rs = new List<Robot>();
        for(int i = 0; i < transform.childCount; i++)
        {
            Robot r = transform.GetChild(i).GetComponent<Robot>();
            if (r.m_tag == tag)
            {
                rs.Add(r);
            }
        }
        return rs.ToArray();
    }
}
