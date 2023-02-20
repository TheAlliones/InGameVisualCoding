using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class ComponentManager : MonoBehaviour
{
    public Data[] executeMethodInComponent(string name, string method)
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            RobotComponent component = transform.GetChild(i).GetComponent<RobotComponent>();
            if(component.m_componentName == name)
            {
                return component.executeMethod(method);
            }
        }
        return null;
    }
}
