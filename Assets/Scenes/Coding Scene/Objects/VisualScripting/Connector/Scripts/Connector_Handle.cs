using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Connector_Handle : MonoBehaviour
{
    public ConnectorNode_Handel m_StartNode;
    public ConnectorNode_Handel m_EndNode;


    public ConnectorType m_type;

    public void updateType()
    {
        if(m_StartNode.m_type == ConnectorType.Data && m_EndNode.m_type == ConnectorType.Data)
        {
            m_type = ConnectorType.Data;
        }else if (m_StartNode.m_type != ConnectorType.Data)
        {
            m_type = m_StartNode.m_type;
        }
        else if (m_EndNode.m_type != ConnectorType.Data)
        {
            m_type = m_EndNode.m_type;
        }
        transform.GetChild(2).GetComponent<Connector_Visuals>().UpdateType();

    }
}
