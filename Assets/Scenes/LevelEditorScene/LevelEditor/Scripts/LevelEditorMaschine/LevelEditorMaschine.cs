using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelEditorMaschine : MonoBehaviour
{
    private LevelEditor m_editor;

    [SerializeField] private LevelEditorTool m_tool;
    [SerializeField] private LevelEditorLayer m_layer;
    [SerializeField] private string m_forgroundTile;
    [SerializeField] private string m_backgroundTile;

    public bool IsLevel()
    {
        return m_editor.m_name != "";
    }
    public bool SetTool(LevelEditorTool tool)
    {
        if(m_tool == tool)
        {
            Utils.movable = true;
            m_tool = LevelEditorTool.None;
            return false;
        }
        Utils.movable = false;
        m_tool = tool;
        return true;
    }
    public bool SetLayer(LevelEditorLayer layer)
    {
        if(m_layer == layer)
        {
            return false;
        }
        m_layer = layer;
        return true;
    }
    public void SetTile(string tile)
    {
        if(m_layer == LevelEditorLayer.Forground)
        {
            m_forgroundTile = tile;
        }else if (m_layer == LevelEditorLayer.Background)
        {
            m_backgroundTile = tile;
        }
    }


    //////////////////
    private void Start()
    {
        m_editor = GetComponent<LevelEditor>();
        SetTool(LevelEditorTool.None);
        SetLayer(LevelEditorLayer.Background);
        SetTile("BaseTile");
        SetLayer(LevelEditorLayer.Forground);
        SetTile("BaseWallTile");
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
                case LevelEditorTool.Eraser:
                    UpdateEraser();
                    break;
                case LevelEditorTool.RectBrush:
                    UpdateRectBrush();
                    break;
            }
        }
    }

    private void UpdateRectBrush()
    {
        
    }
    private void UpdateEraser()
    {
        Vector3 mouse = Utils.GetMousePos();
        int x = (int)(mouse.x + 0.5f);
        int y = (int)(mouse.y + 0.5f);
        m_editor.setTileInForground(x, y,"None");
    }

    private void UpdatePaintBrush()
    {
        Vector3 mouse = Utils.GetMousePos();
        int x = (int) (mouse.x + 0.5f);
        int y = (int) (mouse.y + 0.5f);
        if(m_layer == LevelEditorLayer.Forground)
        {
            m_editor.setTileInForground(x, y, m_forgroundTile);
        }
        if (m_layer == LevelEditorLayer.Background)
        {
            m_editor.setTileInBackground(x, y, m_backgroundTile);
        }
    }


}
