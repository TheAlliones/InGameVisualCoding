using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VisualScripting;

public class Code : MonoBehaviour
{
    public CodeBlockStruct[] m_blocks;
    public Converter compiler;
    private int m_sortingLayer = 0;
    private bool m_onTrashCan = false;
    private Programm m_programm;


    public void Back()
    {
        WorldManager worldManager = GameObject.Find("WorldManager").GetComponent<WorldManager>();
        Compile();
        SaveLoadSystem saveLoadSystem = GameObject.Find("Converter/SaveLoadSystem").GetComponent<SaveLoadSystem>();
        saveLoadSystem.save();
        worldManager.SwitchToWorldScene(m_programm,saveLoadSystem.m_saveString);
    }

    public GameObject addBlock(string name,Vector2 pos)
    {
        if(m_sortingLayer < 5000)
        {
            return loadBlock(getBlockFromString(name), pos);
        }
        return null;
    }
    public void addBlockMid(string name)
    {
        addBlock(name, GetCameraCenterInWorldSpace());
    }
    public void addBlock(string name)
    {
        addBlock(name, Vector2.zero);
    }

    public void removeBlock(GameObject g)
    {
        for(int  i = 0; i < g.transform.GetChild(2).childCount; i++)
        {
            ConnectorNode_Handel node = g.transform.GetChild(2).GetChild(i).GetComponent<ConnectorNode_Handel>();
            Connector_Handle conector = node.m_connectorHandle;
            if (conector)
            {
                conector.m_StartNode.m_connectorHandle = null;
                conector.m_EndNode.m_connectorHandle = null;
                Destroy(conector.gameObject);
            }
        }
        Destroy(g);
    }

    public GameObject getBlockFromString(string s)
    {

        foreach(CodeBlockStruct c in m_blocks)
        {
            if(c.m_name == s)
            {
                return c.m_gameObject;
            }
        }
        return null;
    }

    public GameObject loadBlock(GameObject g, Vector2 pos)
    {
        if (g == null)
        {
            return null;
        }

        GameObject b = Instantiate(g, transform);
        b.name = b.name.Substring(0, b.name.Length - 7);
        b.transform.position = new Vector3(pos.x, pos.y,5000- m_sortingLayer);
        m_sortingLayer += b.GetComponent<BlockSortingOrder>().setSortingOrder(m_sortingLayer);
        return b;
    }

    public void setOnTrashCan(bool value)
    {
        m_onTrashCan = value;
    }
    public bool getOnTrashCan()
    {
        return m_onTrashCan;
    }

    public void Compile()
    {
        List<ConnectorNode_Handel> startNodes = new List<ConnectorNode_Handel>();
        for(int i = 0; i < transform.childCount; i++)
        {
            Transform nodes = transform.GetChild(i).GetChild(2);
            for(int j = 0; j < nodes.childCount; j++)
            {
                ConnectorNode_Handel nc = nodes.GetChild(j).GetComponent<ConnectorNode_Handel>();
                if(nc.m_FunctionName != "")
                {
                    bool valid = true;
                    for(int k = 0; k < startNodes.Count; k++)
                    {
                        if(startNodes[k].m_FunctionName == nc.m_FunctionName)
                        {
                            valid = false;
                        }
                    }
                    if (valid)
                    {
                        startNodes.Add(nc);
                    }
                }
            }
        }
        m_programm = compiler.Convert(startNodes.ToArray());
    }

    Vector2 GetCameraCenterInWorldSpace()
    {
        Camera camera = Camera.main;
        Vector2 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f);
        Vector2 worldCenter = camera.ScreenToWorldPoint(screenCenter);
        return worldCenter;
    }
}
