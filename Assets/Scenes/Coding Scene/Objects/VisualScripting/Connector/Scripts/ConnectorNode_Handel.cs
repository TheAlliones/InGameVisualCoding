using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConnectorNode_Handel : MonoBehaviour
{
    public Connector_Handle m_connectorHandle;
    public bool m_Start_End = true;
    public ConnectorType m_type;
    public string m_FunctionName;
    
    private int m_compilerIndex = 0;
    private bool m_moved;
    private Connector m_connector;



    private void Start()
    {
        m_connector = GameObject.Find("Connectors").GetComponent<Connector>();

    }

    private void OnMouseDown()
    {
        if(m_connectorHandle && m_Start_End)
        {
            m_connectorHandle.m_StartNode = null;
            m_moved = true;
            return;
        }
        if (m_connectorHandle && !m_Start_End)
        {
            m_connectorHandle.m_EndNode = null;
            m_moved = true;
            return;
        }
        if (!m_connectorHandle && m_Start_End)
        {
            m_connectorHandle = m_connector.addConnector();
            m_connectorHandle.m_type = m_type;
            m_connectorHandle.m_StartNode = this;
            m_moved = false;
            return;
        }
        if (!m_connectorHandle && !m_Start_End)
        {
            m_connectorHandle = m_connector.addConnector();
            m_connectorHandle.m_type = m_type;
            m_connectorHandle.m_EndNode = this;
            m_moved = false;
            return;
        }
    }


    private void OnMouseUp()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity);

        if (hit.collider == null)
        {
            Destroy(m_connectorHandle.gameObject);
            return;
        }
        if (hit.collider.name != "Connector_Node")
        {
            Destroy(m_connectorHandle.gameObject);
            return;
        }
        ConnectorNode_Handel other = hit.collider.gameObject.GetComponent<ConnectorNode_Handel>();
        doSearchForNode(other, true);
    }


    private bool doSearchForNode(ConnectorNode_Handel node, bool first)
    {
        if (m_moved)
        {
            if ((node.m_type == ConnectorType.Carry && this.m_type == ConnectorType.Data) || (this.m_type == ConnectorType.Carry && node.m_type == ConnectorType.Data))
            {
                return doCheck(node, first);
                
            }
            if ((node.m_type != this.m_type) && !(node.m_type == ConnectorType.Data || m_type == ConnectorType.Data))
            {
                return doCheck(node, first);
            }
            if (node.m_Start_End != m_Start_End)
            {
                return doCheck(node, first);
            }
            if (node.m_connectorHandle && node != this)
            {
                return doCheck(node, first);
            }
            node.m_connectorHandle = m_connectorHandle;
            if (m_Start_End)
            {
                if(m_connectorHandle == null)
                {
                    return false;
                }
                m_connectorHandle.m_StartNode = node;
            }
            else
            {
                if (m_connectorHandle == null)
                {
                    return false;
                }
                m_connectorHandle.m_EndNode = node;
            }
            m_connectorHandle.updateType();
            if (m_connectorHandle.m_EndNode.transform.parent == m_connectorHandle.m_StartNode.transform.parent)
            {
                return doCheck(node, first);
            }
            if (node != this)
            {
                m_connectorHandle = null;
            }
        }
        if (!m_moved)
        {
            if ((node.m_type == ConnectorType.Carry && this.m_type == ConnectorType.Data) || (this.m_type == ConnectorType.Carry && node.m_type == ConnectorType.Data))
            {
                return doCheck(node, first);
            }
            if (node.m_type != this.m_type && !(node.m_type == ConnectorType.Data || m_type == ConnectorType.Data))
            {
                return doCheck(node, first);
            }
            if (node.transform.parent == transform.parent)
            {
                return doCheck(node, first);
            }
            if (node.m_connectorHandle)
            {
                return doCheck(node, first);
            }
            if (node.m_Start_End == m_Start_End)
            {
                return doCheck(node, first);
            }
            node.m_connectorHandle = m_connectorHandle;
            if (m_Start_End)
            {
                if (m_connectorHandle == null)
                {
                    return false;
                }
                m_connectorHandle.m_EndNode = node;
            }
            else
            {
                if (m_connectorHandle == null)
                {
                    return false;
                }
                m_connectorHandle.m_StartNode = node;
            }
            m_connectorHandle.updateType();
        }
        return true;
    }

    private bool doCheck(ConnectorNode_Handel node, bool first)
    {
        if (first)
        {
            bool worked = false;
            for (int i = 0; i < node.transform.parent.childCount; i++)
            {
                ConnectorNode_Handel o = node.transform.parent.GetChild(i).GetComponent<ConnectorNode_Handel>();
                if (o != node)
                {
                    if (doSearchForNode(o, false))
                    {
                        worked = true;
                    }
                }
            }
            if (!worked)
            {
                Destroy(m_connectorHandle.gameObject);
            }
            return worked;
        }
        return false;
    }

    public void setIndex(int index)
    {
        m_compilerIndex = index;
    }
    public int getIndex()
    {
        return m_compilerIndex ;
    }
}
