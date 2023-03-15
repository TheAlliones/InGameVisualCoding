using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class New_PopUp_Controller : MonoBehaviour
{
    private UIDocument m_document;
    private VisualElement m_root;
    private Button m_newButton;
    private VisualElement m_popUp;
    private TextField m_NameField;
    private TextField m_WidthField;
    private TextField m_HeightField;
    private Button m_createButton;

    public LevelEditor m_levelEditor;

    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_popUp = m_root.Q("NewWindow");
        m_newButton = m_root.Q<Button>("New_Button");
        m_popUp.style.display = DisplayStyle.None;
        m_newButton.clicked += CreatePopUp;
        m_NameField = m_popUp.Q<TextField>("Name_TextField");
        m_WidthField = m_popUp.Q<TextField>("Width_TextField");
        m_HeightField = m_popUp.Q<TextField>("Height_TextField");
        m_createButton = m_root.Q<Button>("Create_Button");
        m_createButton.clicked += CreateNewLevel;
        m_WidthField.RegisterValueChangedCallback(widthchanged);
        m_HeightField.RegisterValueChangedCallback(heightchanged);
    }


    private void widthchanged(ChangeEvent<string> evt)
    {
        foreach(char c in m_WidthField.value)
        {
            if(c < 48 || c > 57)    
            {
                m_WidthField.value = "";
            }
        }
    }
    private void heightchanged(ChangeEvent<string> evt)
    {
        foreach (char c in m_HeightField.value)
        {
            if (c < 48 || c > 57)
            {
                m_HeightField.value = "";
            }
        }

    }

    private void CreatePopUp()
    {
        m_popUp.style.display = DisplayStyle.Flex;
    }

    private void CreateNewLevel()
    {
        m_levelEditor.CreateNewLevel(m_NameField.value, int.Parse(m_WidthField.value), int.Parse(m_HeightField.value));
        m_popUp.style.display = DisplayStyle.None;
    }
}
