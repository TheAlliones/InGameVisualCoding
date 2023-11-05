using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenueController : MonoBehaviour
{
    private UIDocument m_document;
    private VisualElement m_root;

    private Button m_Play_Button;
    private Button m_Editor_Button;
    private Button m_Quit_Button;


    public GameObject m_UI_LevelSelector;

    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_Play_Button = m_root.Q<Button>("Play_Button");
        m_Editor_Button = m_root.Q<Button>("Editor_Button");
        m_Play_Button.RegisterCallback<ClickEvent>(evt => PlayClicked());
        m_Editor_Button.RegisterCallback<ClickEvent>(evt => EditorClicked());
        m_Quit_Button = m_root.Q<Button>("Quit_Button");
        m_Quit_Button.RegisterCallback<ClickEvent>(evt => Application.Quit());
        if (!Directory.Exists(Application.persistentDataPath + "/Levels"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/Levels");
        }
        Application.targetFrameRate = 120;

    }

    private void PlayClicked()
    {
        m_UI_LevelSelector.SetActive(true);
        gameObject.SetActive(false);
    }
    private void EditorClicked()
    {
        SceneManager.LoadScene("LevelEditorScene");
    }
}
