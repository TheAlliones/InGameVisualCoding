using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class addNumber
{
    public double m_value;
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
        double i;
        if (double.TryParse(value, out i))
        {
            m_value = i;
        }
        else
        {
            m_value = 0;
        }
    }

    public void setValue(double value)
    {
        m_value = value;
        m_inputField.text = m_value.ToString();
    }

    public double getValue()
    {
        return m_value;
    }
}
