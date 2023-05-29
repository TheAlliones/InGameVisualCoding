using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveLoadSystem : MonoBehaviour
{
    private Code m_CodeBlocks;
    private Connector m_Connectors;

    public string m_saveString;
    public string m_loadString;

    private void Start()
    {
        m_CodeBlocks = GameObject.Find("Blocks").GetComponent<Code>();
        m_Connectors = GameObject.Find("Connectors").GetComponent<Connector>();
    }

    public void save()
    {
        saveToString();
    }

    public void load()
    {
        loadFromString(m_loadString);
    }

    private void saveToString()
    {
        SaveProgramm save = new SaveProgramm(m_CodeBlocks.transform.childCount, m_Connectors.transform.childCount);
        List<string> addStrings = new List<string>();
        List<double> addNumbers = new List<double>();
        List<bool> addBooleans = new List<bool>();
        for (int i = 0; i < m_CodeBlocks.transform.childCount; i++)
        {
            Transform block = m_CodeBlocks.transform.GetChild(i);
            save.m_blockNames[i] = block.name;
            save.m_blockX[i] = block.position.x;
            save.m_blockY[i] = block.position.y;
            addData aData = block.GetComponent<addData>();
            save.m_blockAddStringsIndex[i] = aData.m_addStrings.Length > 0 ? addStrings.Count : -1;
            save.m_blockAddNumbersIndex[i] = aData.m_addNumbers.Length > 0 ? addNumbers.Count : -1;
            save.m_blockAddBooleansIndex[i] = aData.m_addBooleans.Length > 0 ? addBooleans.Count : -1;
            save.m_blockAddStringsAmount[i] = aData.m_addStrings.Length;
            save.m_blockAddNumbersAmount[i] = aData.m_addNumbers.Length;
            save.m_blockAddBooleansAmount[i] = aData.m_addBooleans.Length;
            addStrings.AddRange(aData.getAddStrings());
            addNumbers.AddRange(aData.getAddNumbers());
            addBooleans.AddRange(aData.getAddBooleans());
        }
        save.m_blockAddStrings = addStrings.ToArray();
        save.m_blockAddNumbers = addNumbers.ToArray();
        save.m_blockAddBooleans = addBooleans.ToArray();
        for (int i = 0; i < m_Connectors.transform.childCount; i++)
        {
            Connector_Handle con = m_Connectors.transform.GetChild(i).GetComponent<Connector_Handle>();
            save.m_conectorType[i] = (int)con.m_type;
            save.m_connectorStartIndex[i] = con.m_StartNode.transform.parent.parent.GetSiblingIndex();
            save.m_connectorStartConectorIndex[i] = con.m_StartNode.transform.GetSiblingIndex();
            save.m_connectorEndIndex[i] = con.m_EndNode.transform.parent.parent.GetSiblingIndex();
            save.m_connectorEndConectorIndex[i] = con.m_EndNode.transform.GetSiblingIndex();
        }
        m_saveString = JsonUtility.ToJson(save);
    }

    private void loadFromString(string loadString)
    {
        SaveProgramm saveProgramm = JsonUtility.FromJson<SaveProgramm>(loadString);
        for (int i = 0; i < saveProgramm.m_blockNames.Length; i++)
        {
            GameObject gblock = m_CodeBlocks.addBlock(saveProgramm.m_blockNames[i], new Vector2(saveProgramm.m_blockX[i], saveProgramm.m_blockY[i]));
            addData aData = gblock.GetComponent<addData>();
            if (saveProgramm.m_blockAddStringsIndex[i] != -1)
            {
                for (int j = 0; j < saveProgramm.m_blockAddStringsAmount[i]; j++)
                {
                    aData.m_addStrings[j].setValue(saveProgramm.m_blockAddStrings[saveProgramm.m_blockAddStringsIndex[i] + j]);
                }
            }
            if (saveProgramm.m_blockAddNumbersIndex[i] != -1)
            {
                for (int j = 0; j < saveProgramm.m_blockAddNumbersAmount[i]; j++)
                {
                    aData.m_addNumbers[j].setValue(saveProgramm.m_blockAddNumbers[saveProgramm.m_blockAddNumbersIndex[i] + j]);
                }
            }
            if (saveProgramm.m_blockAddBooleansIndex[i] != -1)
            {
                for (int j = 0; j < saveProgramm.m_blockAddBooleansAmount[i]; j++)
                {
                    aData.m_addBooleans[j].setValue(saveProgramm.m_blockAddBooleans[saveProgramm.m_blockAddBooleansIndex[i] + j]);
                }
            }
        }
        for (int i = 0; i < saveProgramm.m_conectorType.Length; i++)
        {
            Connector_Handle handle = m_Connectors.addConnector();
            handle.m_type = (ConnectorType)saveProgramm.m_conectorType[i];
            ConnectorNode_Handel start = m_CodeBlocks.transform.GetChild(saveProgramm.m_connectorStartIndex[i]).GetChild(2).GetChild(saveProgramm.m_connectorStartConectorIndex[i]).GetComponent<ConnectorNode_Handel>();
            ConnectorNode_Handel end = m_CodeBlocks.transform.GetChild(saveProgramm.m_connectorEndIndex[i]).GetChild(2).GetChild(saveProgramm.m_connectorEndConectorIndex[i]).GetComponent<ConnectorNode_Handel>();
            handle.m_StartNode = start;
            handle.m_EndNode = end;
            start.m_connectorHandle = handle;
            end.m_connectorHandle = handle;
        }
    }

}
