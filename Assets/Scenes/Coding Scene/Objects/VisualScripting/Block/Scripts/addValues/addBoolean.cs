using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class addBoolean
{
    public bool m_value;
    public Toggle m_toggle;

    public void init()
    {
        m_toggle.onValueChanged.AddListener(UpdateValue);
    }

    public void UpdateValue(bool value)
    {
        if (Utils.overUI)
        {
            return;
        }
        m_value = value;
    }
    public void setValue(bool value)
    {
        m_value = value;
        m_toggle.isOn = value;
    }


    public bool getValue()
    {
        return m_value;
    }
}
