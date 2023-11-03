using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class addString
{
    public string m_value;
    public TMP_InputField m_inputField;

    public void init()
    {
        m_inputField.onValueChanged.AddListener(UpdateValue);
    }

    public void UpdateValue(string value)
    {
        if (Utils.overUI)
        {
            return;
        }
        m_value = value;
    }

    public void setValue(string value)
    {
        m_value = value;
        m_inputField.text = m_value;
    }

    public string getValue()
    {
        return m_value;
    }
}


