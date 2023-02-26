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


    private string saveToString()
    {
        m_saveString = "SAVE 1.1.3ʄl1ʄ";
        for (int i = 0; i < m_CodeBlocks.transform.childCount; i++)
        {
            Transform block = m_CodeBlocks.transform.GetChild(i);
            string blockString = block.name;
            blockString += "ʄl3ʄ";
            blockString += block.position.x;
            blockString += "ʄl3ʄ";
            blockString += block.position.y;
            addData aData = block.GetComponent<addData>();
            blockString += "ʄl3ʄ";
            for (int j = 0; j < aData.m_addStrings.Length; j++)
            {
                blockString += aData.m_addStrings[j].getValue();
                if (j < aData.m_addStrings.Length - 1)
                {
                    blockString += "ʄl4ʄ";
                }
            }
            blockString += "ʄl3ʄ";
            for (int j = 0; j < aData.m_addNumbers.Length; j++)
            {
                blockString += aData.m_addNumbers[j].getValue();
                if (j < aData.m_addNumbers.Length - 1)
                {
                    blockString += "ʄl4ʄ";
                }
            }
            blockString += "ʄl3ʄ";
            for (int j = 0; j < aData.m_addBoolean.Length; j++)
            {
                blockString += aData.m_addBoolean[j].getValue();
                if (j < aData.m_addBoolean.Length - 1)
                {
                    blockString += "ʄl4ʄ";
                }
            }
            if (i < m_CodeBlocks.transform.childCount - 1)
            {
                blockString += "ʄl2ʄ";
            }
            m_saveString += blockString;
        }
        m_saveString += "ʄl1ʄ";

        for (int i = 0; i < m_Connectors.transform.childCount; i++)
        {
            Connector_Handle con = m_Connectors.transform.GetChild(i).GetComponent<Connector_Handle>();
            string connectorString = "" + (int) con.m_type;
            connectorString += "ʄl3ʄ";
            connectorString += con.m_StartNode.transform.parent.parent.GetSiblingIndex();
            connectorString += "ʄl3ʄ";
            connectorString += con.m_StartNode.transform.GetSiblingIndex();
            connectorString += "ʄl3ʄ";
            connectorString += con.m_EndNode.transform.parent.parent.GetSiblingIndex();
            connectorString += "ʄl3ʄ";
            connectorString += con.m_EndNode.transform.GetSiblingIndex();
            if (i < m_Connectors.transform.childCount - 1)
            {
                connectorString += "ʄl2ʄ";
            }
            m_saveString += connectorString;
        }

        return m_saveString;
    }

    private void loadFromString(string loadString)
    {
        if (loadString != "")
        {
            string[] layer = loadString.Split("ʄl1ʄ");
            string[] blocks_layer2 = layer[1].Split("ʄl2ʄ");
            foreach (string block in blocks_layer2)
            {
                string[] args = block.Split("ʄl3ʄ");
                if (args.Length < 3) break;
                GameObject gblock = m_CodeBlocks.addBlock(args[0], new Vector2(float.Parse(args[1]), float.Parse(args[2])));
                if(gblock == null)
                {
                    Debug.Log("null");
                }
                else
                {
                    addData aData = gblock.GetComponent<addData>();
                    if (args.Length > 3)
                    {
                        string[] addStrings = args[3].Split("ʄl4ʄ");
                        string[] addNumbers = args[4].Split("ʄl4ʄ");
                        string[] addBoolean = args[5].Split("ʄl4ʄ");
                        for (int i = 0; i < aData.m_addStrings.Length; i++)
                        {
                            aData.m_addStrings[i].setValue(addStrings[i]);
                        }
                        for (int i = 0; i < aData.m_addNumbers.Length; i++)
                        {
                            aData.m_addNumbers[i].setValue(double.Parse(addNumbers[i]));
                        }
                        for (int i = 0; i < aData.m_addBoolean.Length; i++)
                        {
                            aData.m_addBoolean[i].setValue(bool.Parse(addBoolean[i]));
                        }
                    }
                }
            }
            string[] connector_layer = layer[2].Split("ʄl2ʄ");
            foreach (string connector in connector_layer)
            {
                string[] args = connector.Split("ʄl3ʄ");
                if (args.Length < 5) break;
                Connector_Handle handle = m_Connectors.addConnector();
                handle.m_type = (ConnectorType) int.Parse(args[0]);
                ConnectorNode_Handel start = m_CodeBlocks.transform.GetChild(int.Parse(args[1])).GetChild(2).GetChild(int.Parse(args[2])).GetComponent<ConnectorNode_Handel>();
                ConnectorNode_Handel end = m_CodeBlocks.transform.GetChild(int.Parse(args[3])).GetChild(2).GetChild(int.Parse(args[4])).GetComponent<ConnectorNode_Handel>();
                handle.m_StartNode = start;
                handle.m_EndNode = end;
                start.m_connectorHandle = handle;
                end.m_connectorHandle = handle;
                
            }
        }
    }
}
