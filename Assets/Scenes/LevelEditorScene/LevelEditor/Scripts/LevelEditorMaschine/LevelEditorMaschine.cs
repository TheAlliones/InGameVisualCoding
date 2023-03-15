using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelEditorMaschine : MonoBehaviour
{

    private LevelEditorTool m_tool = LevelEditorTool.None;

    public bool SetTool(LevelEditorTool tool)
    {
        if(m_tool == tool)
        {
            m_tool = LevelEditorTool.None;
            return false;
        }
        m_tool = tool;
        return true;
    }





    //////////////////
    private LevelEditor m_editor;

    private void Start()
    {
        m_editor = GetComponent<LevelEditor>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (Utils.overUI) return;
            switch(m_tool)
            {
                case LevelEditorTool.PaintBrush:
                    UpdatePaintBrush();
                    break;
            }
        }
    }

    private void UpdatePaintBrush()
    {
        Vector3 mouse = GetMousePos();
        int x = (int) (mouse.x + 0.5f);
        int y = (int) (mouse.y + 0.5f);
        m_editor.setTileInForground(x, y, "BaseWallTile");
    }

    private Vector3 GetMousePos()
    {
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        mousePos.z = 1;
        return mousePos;
    }
}
