using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class ComponentManager : MonoBehaviour
{
    private Dictionary<string, int> m_componentsActivated;

    public void ResetManager()
    {
        m_componentsActivated = new Dictionary<string, int>();
    }

    public Data[] executeMethodInComponentM(string name, string method, Data[] data)
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            RobotComponent component = transform.GetChild(i).GetComponent<RobotComponent>();
            if(component.m_componentName == name)
            {
                if (!m_componentsActivated.ContainsKey(component.m_componentName)){
                    m_componentsActivated[component.m_componentName] = 0;
                }
                m_componentsActivated[component.m_componentName]++;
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

    public int getComponentActivated(string name)
    {
        if (m_componentsActivated.ContainsKey(name))
        {
            if (m_componentsActivated[name] > 0)
            {
                int d = m_componentsActivated[name];
                m_componentsActivated[name] = 0;
                return d;
            }
        }
        return 0;
    }
}
