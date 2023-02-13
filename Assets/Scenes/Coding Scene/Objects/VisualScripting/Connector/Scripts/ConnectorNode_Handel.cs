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
        if (m_moved)
        {
            if((other.m_type == ConnectorType.Carry && this.m_type == ConnectorType.Data) ||(this.m_type == ConnectorType.Carry && other.m_type == ConnectorType.Data))
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if((other.m_type != this.m_type) && !(other.m_type == ConnectorType.Data || m_type == ConnectorType.Data))
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other.m_Start_End != m_Start_End)
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other.m_connectorHandle && other !=this)
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            other.m_connectorHandle = m_connectorHandle;
            if (m_Start_End)
            {
                m_connectorHandle.m_StartNode = other;
            }
            else
            {
                m_connectorHandle.m_EndNode = other;
            }
            m_connectorHandle.updateType();
            if (m_connectorHandle.m_EndNode.transform.parent == m_connectorHandle.m_StartNode.transform.parent)
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other != this)
            {
                m_connectorHandle = null;
            }
        }
        if (!m_moved)
        {
            if ((other.m_type == ConnectorType.Carry && this.m_type == ConnectorType.Data) || (this.m_type == ConnectorType.Carry && other.m_type == ConnectorType.Data))
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other.m_type != this.m_type && !(other.m_type == ConnectorType.Data || m_type == ConnectorType.Data))
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other.transform.parent == transform.parent)
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other.m_connectorHandle)
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            if (other.m_Start_End == m_Start_End)
            {
                Destroy(m_connectorHandle.gameObject);
                return;
            }
            other.m_connectorHandle = m_connectorHandle;
            if (m_Start_End)
            {
                m_connectorHandle.m_EndNode = other;
            }
            else
            {
                m_connectorHandle.m_StartNode = other;
            }
            m_connectorHandle.updateType();
        }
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
