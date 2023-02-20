using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public abstract class RobotComponent : MonoBehaviour
{
    public string m_componentName;

    public RobotComponent(string name)
    {
        m_componentName = name;
    }
    public abstract Data[] executeMethod(string method);
}
