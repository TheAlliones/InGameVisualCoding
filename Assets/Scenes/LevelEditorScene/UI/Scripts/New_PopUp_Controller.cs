using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class New_PopUp_Controller : MonoBehaviour
{
    private UIDocument m_document;
    private VisualElement m_root;
    private Button m_newButton;
    private Button m_saveButton;
    private Button m_exportButton;
    private Button m_importButton;
    private VisualElement m_popUp;
    private TextField m_NameField;
    private TextField m_WidthField;
    private TextField m_HeightField;
    private Button m_createButton;
    private Button m_backButton;

    public LevelEditor m_levelEditor;
    public LevelSaveLoadSystem m_saveLoadSystem;


    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_popUp = m_root.Q("NewWindow");
        m_newButton = m_root.Q<Button>("New_Button");
        m_popUp.style.display = DisplayStyle.None;
        m_newButton.clicked += CreatePopUp;
        m_saveButton = m_root.Q<Button>("Save_Button");
        m_saveButton.clicked += m_saveLoadSystem.Save;
        m_exportButton = m_root.Q<Button>("Export_Button");
        m_exportButton.clicked += m_saveLoadSystem.Export;
        m_importButton = m_root.Q<Button>("Import_Button");
        m_importButton.clicked += m_saveLoadSystem.Import;
        m_NameField = m_popUp.Q<TextField>("Name_TextField");
        m_WidthField = m_popUp.Q<TextField>("Width_TextField");
        m_HeightField = m_popUp.Q<TextField>("Height_TextField");
        m_createButton = m_root.Q<Button>("Create_Button");
        m_createButton.clicked += CreateNewLevel;
        m_WidthField.RegisterValueChangedCallback(widthchanged);
        m_HeightField.RegisterValueChangedCallback(heightchanged);
        m_backButton = m_root.Q<Button>("Back_Button");
        m_backButton.RegisterCallback<ClickEvent>(evt => BackToMenue());
    }
    private void BackToMenue()
    {
        Destroy(GameObject.Find("WorldManager"));
        SceneManager.LoadScene("MenueScene");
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
