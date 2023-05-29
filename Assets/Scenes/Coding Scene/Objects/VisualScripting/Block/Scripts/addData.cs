using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class addData : MonoBehaviour
{
    public addString[] m_addStrings;
    public addNumber[] m_addNumbers;
    public addBoolean[] m_addBooleans;

    private void Start()
    {
        foreach(addString s in m_addStrings)
        {
            s.init();
        }
        foreach (addNumber s in m_addNumbers)
        {
            s.init();
        }
        foreach (addBoolean s in m_addBooleans)
        {
            s.init();
        }
    }

    public Data[] getData()
    {
        Data[] d = new Data[m_addStrings.Length + m_addNumbers.Length + m_addBooleans.Length];
        int j = 0;
        for(int i = 0; i < m_addStrings.Length; i++)
        {
            d[j] = new Text(m_addStrings[i].getValue());
            j++;
        }
        for (int i = 0; i < m_addNumbers.Length; i++)
        {
            d[j] = new Number(m_addNumbers[i].m_value);
            j++;
        }
        for (int i = 0; i < m_addBooleans.Length; i++)
        {
            d[j] = new Boolean(m_addBooleans[i].m_value);
            j++;
        }
        return d;
    }

    public string[] getAddStrings()
    {
        string[] s = new string[m_addStrings.Length];
        int i = 0;
        foreach(addString a in m_addStrings)
        {
            s[i] = a.m_value;
            i++;
        }
        return s;
    }
    public double[] getAddNumbers()
    {
        double[] s = new double[m_addNumbers.Length];
        int i = 0;
        foreach (addNumber a in m_addNumbers)
        {
            s[i] = a.m_value;
            i++;
        }
        return s;
    }
    public bool[] getAddBooleans()
    {
        bool[] s = new bool[m_addBooleans.Length];
        int i = 0;
        foreach (addBoolean a in m_addBooleans)
        {
            s[i] = a.m_value;
            i++;
        }
        return s;
    }

}
