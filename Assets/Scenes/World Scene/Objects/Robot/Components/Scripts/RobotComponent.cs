using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public abstract class RobotComponent : MonoBehaviour
{
    public string m_componentName;
    protected Robot m_robot;


    public RobotComponent(string name)
    {
        m_componentName = name;
    }
    public void Start()
    {
        m_robot = transform.parent.parent.GetComponent<Robot>();
    }
    public abstract Data[] executeMethod(string method,Data[] data);
}
