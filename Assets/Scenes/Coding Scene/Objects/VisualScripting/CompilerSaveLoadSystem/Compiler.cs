using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class Compiler : MonoBehaviour
{
    private List<Transform> m_alreadyAdded;
    private int m_alreadyAddedOffset;
    private Programm m_programm;

    public Programm Compile(ConnectorNode_Handel[] functionStarts)
    {
        m_programm = new Programm();
        m_alreadyAddedOffset = 0;
        if (functionStarts.Length < 1) { return null; }
        for(int fi = 0; fi < functionStarts.Length; fi++)
        {
            m_alreadyAdded = new List<Transform>();
            int index = addExpressionsFromNode(functionStarts[fi]);
            for (int ei = 0; ei < m_alreadyAdded.Count; ei++)
            {
                for (int i = 0; i < m_alreadyAdded[ei].childCount; i++)
                {
                    m_alreadyAdded[ei].GetChild(i).gameObject.GetComponent<ConnectorNode_Handel>().setIndex(ei);
                }
            }

            for (int ei = 0; ei < m_alreadyAdded.Count; ei++)
            {
                addData ad = m_alreadyAdded[ei].parent.GetComponent<addData>();
                m_programm.setupExpression(ei+ m_alreadyAddedOffset, getInputConnections(m_alreadyAdded[ei]), getFollowing(m_alreadyAdded[ei]), ad.getData());
            }
            m_alreadyAddedOffset += m_alreadyAdded.Count;
            m_alreadyAdded.Clear();
            if(index != -1)
            {
                m_programm.addFunction(functionStarts[fi].m_FunctionName, index);
            }
        }
        return m_programm;
    }

    //setting up
    private string[] getInputConnections(Transform t) {
        int d = 0;
        for (int i = 0; i < t.childCount; i++)
        {
            ConnectorNode_Handel ch = t.GetChild(i).GetComponent<ConnectorNode_Handel>();
            if (!(ch.m_type == ConnectorType.Carry || ch.m_Start_End))
            {
                d++;
            }
        }
        string[] cons = new string[d];
        d = 0;
        for (int i = 0; i < t.childCount; i++)
        {
            ConnectorNode_Handel ch = t.GetChild(i).GetComponent<ConnectorNode_Handel>();
            if(!(ch.m_type == ConnectorType.Carry || ch.m_Start_End))
            {
                if (ch.m_connectorHandle)
                {
                    int ie = getIndexOfOther(ch);
                    ConnectorNode_Handel ipN = ch.m_connectorHandle.m_StartNode == ch ? ch.m_connectorHandle.m_EndNode : ch.m_connectorHandle.m_StartNode;
                    int ipm = 0;
                    for(int jd = 0; jd < ipN.transform.GetSiblingIndex(); jd++)
                    {
                        ConnectorNode_Handel nd = ipN.transform.parent.GetChild(jd).GetComponent<ConnectorNode_Handel>();
                        if (!nd.m_Start_End)
                        {
                            ipm++;
                        }else if(nd.m_type == ConnectorType.Carry)
                        {
                            ipm++;
                        }
                    }
                    int ip = ipN.transform.GetSiblingIndex();
                    ip -= ipm;
                    cons[d] = "" + (ie + m_alreadyAddedOffset) + "/" + ip;
                }
                else
                {
                    cons[d] = "-1";
                }
                d++;
            }
        }
        return cons;
    }


    private int getIndexOfOther(ConnectorNode_Handel ch) {
        ConnectorNode_Handel other = ch.m_connectorHandle.m_StartNode == ch ? ch.m_connectorHandle.m_EndNode : ch.m_connectorHandle.m_StartNode;
        return other.getIndex();
    }

    private int[] getFollowing(Transform t) {
        int d = 0;
        for (int i = 0; i < t.childCount; i++)
        {
            ConnectorNode_Handel ch = t.GetChild(i).GetComponent<ConnectorNode_Handel>();
            if (ch.m_type == ConnectorType.Carry && ch.m_Start_End)
            {
                d++;
            }
        }
        int[] cons = new int[d];
        int j = 0;
        for (int i = 0; i < t.childCount; i++)
        {
            ConnectorNode_Handel ch = t.GetChild(i).GetComponent<ConnectorNode_Handel>();
            if (ch.m_Start_End && ch.m_type == ConnectorType.Carry)
            {
                if (ch.m_connectorHandle)
                {
                    cons[j] = getIndexOfOther(ch) + m_alreadyAddedOffset;
                    j++;
                }
                else
                {
                    cons[j] = -1;
                    j++;
                }
            }
        }
        return cons;
    }





    //adding Expression
    private int addExpressionsFromNode(ConnectorNode_Handel node)
    {
        if (!node.m_connectorHandle) return -1;
        ConnectorNode_Handel other = node.m_connectorHandle.m_StartNode == node ? node.m_connectorHandle.m_EndNode : node.m_connectorHandle.m_StartNode;
        if (m_alreadyAdded.Contains(other.transform.parent)) return -1;
        string name = getNameFromNode(other);
        int index = m_programm.getAmount();
        if (m_programm.addExpression(name)){ m_alreadyAdded.Add(other.transform.parent); }
        ConnectorNode_Handel[] nodes = getNodes(other);
        foreach (ConnectorNode_Handel n in nodes)
        {
            addExpressionsFromNode(n);
        }
        return index;
    }

    private ConnectorNode_Handel[] getNodes(ConnectorNode_Handel node) {
        ConnectorNode_Handel[] nodes = new ConnectorNode_Handel[node.transform.parent.childCount];
        for(int i = 0; i < nodes.Length; i++)
        {
            ConnectorNode_Handel h = node.transform.parent.GetChild(i).GetComponent<ConnectorNode_Handel>();
            nodes[i] = h;
        }
        return nodes;
    }

    private string getNameFromNode(ConnectorNode_Handel node)
    {
        return node.transform.parent.parent.name;
    }
}
