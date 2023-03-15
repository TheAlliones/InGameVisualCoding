using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EditorToolsInterfaceController : MonoBehaviour
{
    public LevelEditorMaschine levelEditor;

    private UIDocument m_document;
    private VisualElement m_root;

    private Button m_paintBrushButton;

    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_paintBrushButton = m_root.Q<Button>("PaintBrush_Button");
        m_paintBrushButton.RegisterCallback<ClickEvent>(evt => levelEditor.SetTool(LevelEditorTool.PaintBrush));
    }


}
