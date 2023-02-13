using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class addData : MonoBehaviour
{
    public addString[] m_addStrings;
    public addNumber[] m_addNumbers;
    public addBoolean[] m_addBoolean;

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
        foreach (addBoolean s in m_addBoolean)
        {
            s.init();
        }
    }


    public Data[] getData()
    {
        Data[] d = new Data[m_addStrings.Length + m_addNumbers.Length + m_addBoolean.Length];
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
        for (int i = 0; i < m_addBoolean.Length; i++)
        {
            d[j] = new Boolean(m_addBoolean[i].m_value);
            j++;
        }
        return d;
    }
}
