using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EditorToolsInterfaceController : MonoBehaviour
{
    public LevelEditorMaschine levelEditor;
    public LevelTileStruct[] m_forgroundTiles;
    public LevelTileStruct[] m_backgroundTiles;
    public VisualTreeAsset m_tileSelectorItem;

    private UIDocument m_document;
    private VisualElement m_root;

    private Button m_paintBrushButton;
    private Button m_eraserButton;
    private Button m_rectBrushButton;

    private VisualElement m_layerSelector; 
    private Button m_forgroudButton;
    private Button m_backgroundButton;

    private VisualElement m_tileSelector;

    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_paintBrushButton = m_root.Q<Button>("PaintBrush_Button");
        m_paintBrushButton.RegisterCallback<ClickEvent>(evt => paintBrushClick());
        m_layerSelector = m_root.Q("LayerSelector");
        m_layerSelector.style.display = DisplayStyle.None;
        m_forgroudButton = m_layerSelector.Q<Button>("Forground_Button");
        m_forgroudButton.RegisterCallback<ClickEvent>(evt => forgroudLayerClick());
        m_backgroundButton = m_layerSelector.Q<Button>("Background_Button");
        m_backgroundButton.RegisterCallback<ClickEvent>(evt => backgroundLayerClick());
        m_tileSelector = m_root.Q("TileSelector");
        loadTilesInSelector(true);
        m_tileSelector.style.display = DisplayStyle.None;
        m_eraserButton = m_root.Q<Button>("Eraser_Button");
        m_eraserButton.RegisterCallback<ClickEvent>(evt => eraserClick());
        m_rectBrushButton = m_root.Q<Button>("RectBrush_Button");
        m_rectBrushButton.RegisterCallback<ClickEvent>(evt => rectBrushClick());
    }
    

    private void forgroudLayerClick()
    {
        loadTilesInSelector(true);
        levelEditor.SetLayer(LevelEditorLayer.Forground);
    }
    private void backgroundLayerClick()
    {
        loadTilesInSelector(false);
        levelEditor.SetLayer(LevelEditorLayer.Background);
    }

    private void paintBrushClick()
    {
        m_layerSelector.style.display = DisplayStyle.None;
        m_tileSelector.style.display = DisplayStyle.None;
        if (levelEditor.SetTool(LevelEditorTool.PaintBrush))
        {
            m_layerSelector.style.display = DisplayStyle.Flex;
            m_tileSelector.style.display = DisplayStyle.Flex;
        }
    }

    private void eraserClick()
    {
        m_layerSelector.style.display = DisplayStyle.None;
        m_tileSelector.style.display = DisplayStyle.None;
        levelEditor.SetTool(LevelEditorTool.Eraser);
    }

    private void rectBrushClick()
    {
        m_layerSelector.style.display = DisplayStyle.None;
        m_tileSelector.style.display = DisplayStyle.None;
        if (levelEditor.SetTool(LevelEditorTool.RectBrush))
        {
            m_layerSelector.style.display = DisplayStyle.Flex;
            m_tileSelector.style.display = DisplayStyle.Flex;
        }
    }

    private void loadTilesInSelector(bool forground)
    {
        m_tileSelector.Clear();
        if (forground)
        {
            for (int i = 0; i < m_forgroundTiles.Length; i++)
            {
                VisualElement item = m_tileSelectorItem.Instantiate();
                item.Q("item").style.backgroundImage = new StyleBackground(m_forgroundTiles[i].m_image);
                m_tileSelector.Add(item);
                item.name = m_forgroundTiles[i].m_name;
                item.RegisterCallback<MouseDownEvent>(evt => levelEditor.SetTile(item.name));
            }
        }
        else
        {
            for (int i = 0; i < m_backgroundTiles.Length; i++)
            {
                VisualElement item = m_tileSelectorItem.Instantiate();
                item.Q("item").style.backgroundImage = new StyleBackground(m_backgroundTiles[i].m_image);
                m_tileSelector.Add(item);
                item.name = m_backgroundTiles[i].m_name;
                item.RegisterCallback<MouseDownEvent>(evt => levelEditor.SetTile(item.name));
            }
        }
    }
}
