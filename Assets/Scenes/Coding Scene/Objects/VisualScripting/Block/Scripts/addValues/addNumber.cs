using System;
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
    public TMP_Dropdown m_dropDownField;

    public void init()
    {
        if(m_inputField != null)
        {
            m_inputField.onValueChanged.AddListener(UpdateValue);
        }
        if(m_dropDownField != null)
        {
            m_dropDownField.onValueChanged.AddListener(UpdateValue);
        }
    }

    private void UpdateValue(int value)
    {
        if (Utils.overUI)
        {
            return;
        }
        m_value = value;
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
        if (m_inputField != null)
        {
            m_inputField.text = m_value.ToString();
        }
        if (m_dropDownField != null)
        {
            m_dropDownField.value = (int)m_value;
        }
    }
    public double getValue()
    {
        return m_value;
    }
}
