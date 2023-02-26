using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class ComponentManager : MonoBehaviour
{
    public Data[] executeMethodInComponentM(string name, string method, Data[] data)
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            RobotComponent component = transform.GetChild(i).GetComponent<RobotComponent>();
            if(component.m_componentName == name)
            {
                return component.executeMethod(method, data);
            }
        }
        Utils.console.Log("Debug", "Component " + name + " wasn't found!");
        return null;
    }
    public Data[] executeMethodInComponentS(string name, string method, Data data)
    {
        Data[] datas = new Data[] { data };
        return executeMethodInComponentM(name, method, datas);
    }
}
