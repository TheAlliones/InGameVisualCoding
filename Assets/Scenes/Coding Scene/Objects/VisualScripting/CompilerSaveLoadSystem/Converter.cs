using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VisualScripting;

public class Converter : MonoBehaviour
{
    private List<Transform> m_alreadyAdded;
    private int m_alreadyAddedOffset;
    private Programm m_programm;

    public Programm Convert(ConnectorNode_Handel[] functionStarts)
    {
        m_programm = new Programm();
        m_alreadyAddedOffset = 0;
        if (functionStarts.Length < 1) { return null; }
        for(int fi = 0; fi < functionStarts.Length; fi++)
        {
            m_alreadyAdded = new List<Transform>();
            int index = AddExpressionsFromNode(functionStarts[fi]);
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
                m_programm.setupExpression(ei+ m_alreadyAddedOffset, GetInputConnections(m_alreadyAdded[ei]), GetFollowing(m_alreadyAdded[ei]), ad.getData());
            }
            m_alreadyAddedOffset += m_alreadyAdded.Count;
            m_alreadyAdded.Clear();
            if(index != -1)
            {
                m_programm.addEvent(functionStarts[fi].m_FunctionName, index);
            }
        }
        return m_programm;
    }
    //setting up
    private string[] GetInputConnections(Transform t) {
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
                    int ie = GetIndexOfOther(ch);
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
    private int GetIndexOfOther(ConnectorNode_Handel ch) {
        ConnectorNode_Handel other = ch.m_connectorHandle.m_StartNode == ch ? ch.m_connectorHandle.m_EndNode : ch.m_connectorHandle.m_StartNode;
        return other.getIndex();
    }
    private int[] GetFollowing(Transform t) {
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
                    cons[j] = GetIndexOfOther(ch) + m_alreadyAddedOffset;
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
    private int AddExpressionsFromNode(ConnectorNode_Handel node)
    {
        if (!node.m_connectorHandle) return -1;
        ConnectorNode_Handel other = node.m_connectorHandle.m_StartNode == node ? node.m_connectorHandle.m_EndNode : node.m_connectorHandle.m_StartNode;
        if (m_alreadyAdded.Contains(other.transform.parent)) return -1;
        string name = GetNameFromNode(other);
        int index = m_programm.getAmount();
        if (m_programm.addExpression(name)){ m_alreadyAdded.Add(other.transform.parent); }
        ConnectorNode_Handel[] nodes = getNodes(other);
        foreach (ConnectorNode_Handel n in nodes)
        {
            AddExpressionsFromNode(n);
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
    private string GetNameFromNode(ConnectorNode_Handel node)
    {
        return node.transform.parent.parent.name;
    }


    public static Programm ConvertProgrammOnSave(SaveProgramm save)
    {
        Programm programm = new Programm();
        int[] indextable = new int[save.m_blockNames.Length];
        int[] functiontable = new int[save.m_blockNames.Length];
        for(int i = 0; i < save.m_blockFunctionName.Length; i++)
        {
            if(save.m_blockFunctionName[i] != "")
            {
                functiontable[i] = -1;
            }
        }
        int index = 0;
        for(int i = 0; i < indextable.Length; i++)
        {
            if(functiontable[i] != -1)
            {
                indextable[i] = index;
                index++;
            }
            else
            {
                indextable[i] = -1;
            }
        }
        int inputIndex = 0;
        int followingIndex = 0;
        for (int i = 0; i < save.m_blockNames.Length; i++)
        {
            programm.addExpression(save.m_blockNames[i]);
            List<string> inputs = new List<string>();
            List<int> following = new List<int>();
            if (save.m_blockFunctionName[i] == "")
            {
                for (int j = 0; j < save.m_blockInputConnectionAmount[i]; j++)
                {
                    int exp = save.m_blockInputConnectionIndex[inputIndex + j];
                    int ind = save.m_blockInputConnectionIndexIndex[inputIndex + j];
                    if (exp == -1)
                    {
                        inputs.Add("-1");
                    }
                    else if(exp != -2)
                    {
                        inputs.Add(indextable[exp] + "/" + ind);
                    }
                }
                for (int j = 0; j < save.m_blockFollowingAmount[i]; j++)
                {
                    int ind = save.m_blockFollowingIndex[followingIndex + j];
                    if (ind == -1)
                    {
                        following.Add(-1);
                    }
                    else if (ind != -2)
                    {
                        following.Add(indextable[ind]);
                    }
                }
                addString[] addStrings = new addString[0];
                addNumber[] addNumbers = new addNumber[0];
                addBoolean[] addBooleans = new addBoolean[0];
                if (save.m_blockAddNumbersIndex[i] != -1)
                {
                    for (int f = 0; f < save.m_blockAddNumbersAmount[i]; f++)
                    {
                        addNumbers = new addNumber[save.m_blockAddNumbersAmount[i]];
                        addNumbers[f] = new addNumber();
                        addNumbers[f].m_value = save.m_blockAddNumbers[save.m_blockAddNumbersIndex[i] + f];
                    }
                }
                if (save.m_blockAddStringsIndex[i] != -1)
                {
                    for (int f = 0; f < save.m_blockAddStringsAmount[i]; f++)
                    {
                        addStrings = new addString[save.m_blockAddStringsAmount[i]];
                        addStrings[f] = new addString();
                        addStrings[f].m_value = save.m_blockAddStrings[save.m_blockAddStringsIndex[i] + f];
                    }
                }
                if (save.m_blockAddBooleansIndex[i] != -1)
                {
                    for (int f = 0; f < save.m_blockAddBooleansAmount[i]; f++)
                    {
                        addBooleans = new addBoolean[save.m_blockAddBooleansAmount[i]];
                        addBooleans[f] = new addBoolean();
                        addBooleans[f].m_value = save.m_blockAddBooleans[save.m_blockAddBooleansIndex[i] + f];
                    }
                }
                Data[] addData = new Data[addStrings.Length + addNumbers.Length + addBooleans.Length];
                int ja = 0;
                for (int d = 0; d < addStrings.Length; d++)
                {
                    addData[ja] = new Text(addStrings[d].getValue());
                    ja++;
                }
                for (int d = 0; d < addNumbers.Length; d++)
                {
                    addData[ja] = new Number(addNumbers[d].m_value);
                    ja++;
                }
                for (int d = 0; d < addBooleans.Length; d++)
                {
                    addData[ja] = new Boolean(addBooleans[d].m_value);
                    ja++;
                }
                if(indextable[i] > -1)
                {
                    programm.setupExpression(indextable[i], inputs.ToArray(), following.ToArray(), addData);
                }
            }
            else
            {
                for(int j = 0; j < save.m_connectorStartIndex.Length; j++)
                {
                    if(save.m_connectorStartIndex[j] == i)
                    {
                        programm.addEvent(save.m_blockFunctionName[i], indextable[save.m_connectorEndIndex[j]]);
                    }
                }
            }
            inputIndex += save.m_blockInputConnectionAmount[i];
            followingIndex += save.m_blockFollowingAmount[i];
            
        }
        return programm;
    }
}
