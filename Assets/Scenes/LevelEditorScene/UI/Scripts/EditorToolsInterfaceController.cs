using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EditorToolsInterfaceController : MonoBehaviour
{
    public static EditorToolsInterfaceController instance;

    public LevelEditorMaschine m_levelEditorMaschine;
    public LevelEditor m_levelEditor;
    public RobotEditor m_robotEditor;
    public LevelTileStruct[] m_forgroundTiles;
    public LevelTileStruct[] m_backgroundTiles;
    public VisualTreeAsset m_tileSelectorItem;

    private UIDocument m_document;
    private VisualElement m_root;

    private Button m_paintBrushButton;
    private Button m_eraserButton;
    private Button m_codeButton;
    private Button m_robotButton;
    private Button m_levelTextButton;

    private VisualElement m_levelTextSelector;
    private TextField m_startLevelTextField;
    private TextField m_endLevelTextField;

    private VisualElement m_layerSelector; 
    private Button m_forgroudButton;
    private Button m_backgroundButton;

    private VisualElement m_tileSelector;

    private VisualElement m_robotSelector;
    private Button m_robotSelectorNext;
    private Button m_robotSelectorPrevious;

    private VisualElement m_robotPropertiesSelector;

    private void Start()
    {
        if (instance == null)
        {

            instance = this;
        }
        else
        {
            Destroy(instance);
            instance = this;
        }
        Init();

    }

    public void Init()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_paintBrushButton = m_root.Q<Button>("PaintBrush_Button");
        m_paintBrushButton.RegisterCallback<ClickEvent>(evt => paintBrushClick());
        m_layerSelector = m_root.Q("LayerSelector");
        m_forgroudButton = m_layerSelector.Q<Button>("Forground_Button");
        m_forgroudButton.RegisterCallback<ClickEvent>(evt => forgroudLayerClick());
        m_backgroundButton = m_layerSelector.Q<Button>("Background_Button");
        m_backgroundButton.RegisterCallback<ClickEvent>(evt => backgroundLayerClick());
        m_tileSelector = m_root.Q("TileSelector");
        loadTilesInSelector(true);
        m_eraserButton = m_root.Q<Button>("Eraser_Button");
        m_eraserButton.RegisterCallback<ClickEvent>(evt => eraserClick());
        m_levelTextButton = m_root.Q<Button>("LevelText_Button");
        m_levelTextButton.RegisterCallback<ClickEvent>(evt => levelTextClick());
        m_levelTextSelector = m_root.Q("LevelTextSelector");
        m_startLevelTextField = m_levelTextSelector.Q<TextField>("StartTextField");
        m_endLevelTextField = m_levelTextSelector.Q<TextField>("EndTextField");
        m_startLevelTextField.RegisterValueChangedCallback(v => m_levelEditor.m_startText = v.newValue);
        m_endLevelTextField.RegisterValueChangedCallback(v => m_levelEditor.m_endText = v.newValue);
        m_codeButton = m_root.Q<Button>("Code_Button");
        m_codeButton.RegisterCallback<ClickEvent>(evt => codeClick());
        m_robotButton = m_root.Q<Button>("Robot_Button");
        m_robotButton.RegisterCallback<ClickEvent>(evt => robotClick());
        m_robotSelector = m_root.Q("RobotSelector");
        m_robotSelectorNext = m_root.Q<Button>("RobotSelector_Next_Button");
        m_robotSelectorNext.RegisterCallback<ClickEvent>(evt => m_robotEditor.Next());
        m_robotSelectorPrevious = m_root.Q<Button>("RobotSelector_Previous_Button");
        m_robotSelectorPrevious.RegisterCallback<ClickEvent>(evt => m_robotEditor.Previous());
        m_robotPropertiesSelector = m_root.Q("RobotPropertiesSelector");
        m_robotEditor.SetTagField(m_robotPropertiesSelector.Q<TextFieldAutoFit>("RobotPropertiesSelector_TagField"));
        HideAllSelector();
    }

    public void setLevelTexts(string start, string end)
    {
        m_startLevelTextField.value = start;
        m_endLevelTextField.value = end;
    }
    private void robotClick()
    {
        m_levelEditorMaschine.SetTool(LevelEditorTool.None);
        if (!m_levelEditorMaschine.IsLevel()) return;
        if (m_robotEditor.SelectedTool())
        {
            HideAllSelector();
            m_robotSelector.style.display = DisplayStyle.Flex;
            m_robotPropertiesSelector.style.display = DisplayStyle.Flex;
        }
        else
        {
            HideAllSelector();
        }
    }
    private void codeClick()
    {
        m_robotEditor.UnSelected();
        m_levelEditorMaschine.SetTool(LevelEditorTool.None);
        HideAllSelector();
        if (!m_levelEditorMaschine.IsLevel()) return;
        GameObject.Find("WorldManager").GetComponent<WorldManager>().SwitchToCodingScene(GameObject.Find("Robots").transform.GetChild(0).GetComponent<Robot>(),false);
    }
    private void forgroudLayerClick()
    {
        loadTilesInSelector(true);
        m_levelEditorMaschine.SetLayer(LevelEditorLayer.Forground);
    }
    private void backgroundLayerClick()
    {
        loadTilesInSelector(false);
        m_levelEditorMaschine.SetLayer(LevelEditorLayer.Background);
    }
    private void paintBrushClick()
    {
        m_robotEditor.UnSelected();
        HideAllSelector();
        if (m_levelEditorMaschine.SetTool(LevelEditorTool.PaintBrush))
        {
            m_layerSelector.style.display = DisplayStyle.Flex;
            m_tileSelector.style.display = DisplayStyle.Flex;
        }
    }
    private void eraserClick()
    {
        m_robotEditor.UnSelected();
        HideAllSelector();
        m_levelEditorMaschine.SetTool(LevelEditorTool.Eraser);
    }
    private void levelTextClick()
    {
        m_robotEditor.UnSelected();
        if (m_levelTextSelector.style.display == DisplayStyle.Flex)
        {
            HideAllSelector();
        }
        else
        {
            HideAllSelector();
            m_levelTextSelector.style.display = DisplayStyle.Flex;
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
                item.RegisterCallback<MouseDownEvent>(evt => m_levelEditorMaschine.SetTile(item.name));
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
                item.RegisterCallback<MouseDownEvent>(evt => m_levelEditorMaschine.SetTile(item.name));
            }
        }
    }
    private void HideAllSelector()
    {
        m_layerSelector.style.display = DisplayStyle.None;
        m_tileSelector.style.display = DisplayStyle.None;
        m_robotSelector.style.display = DisplayStyle.None;
        m_robotPropertiesSelector.style.display = DisplayStyle.None;
        m_levelTextSelector.style.display = DisplayStyle.None;
    }
}
