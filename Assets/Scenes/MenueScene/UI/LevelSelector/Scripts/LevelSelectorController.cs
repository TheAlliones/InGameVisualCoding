using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LevelSelectorController : MonoBehaviour
{
    private LevelSave[] m_resourceLevels;
    private LevelSave[] m_userLevels;
    private int m_index;

    private UIDocument m_document;
    private VisualElement m_root;

    private Button m_Previous_Button;
    private Button m_Next_Button;

    private LabelAutoFit[] m_CardNames;
    private Button[] m_PlayButtons;
    private Button[] m_EditButtons;

    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_Previous_Button = m_root.Q<Button>("Previous_Button");
        m_Next_Button = m_root.Q<Button>("Next_Button");
        m_Next_Button.RegisterCallback<ClickEvent>(evt => m_index = (m_index <= (m_userLevels.Length + m_resourceLevels.Length)-4) ? m_index + 1 : m_index);
        m_Previous_Button.RegisterCallback<ClickEvent>(evt => m_index = (m_index > 0) ? m_index - 1 : m_index);
        m_Next_Button.RegisterCallback<ClickEvent>(evt => UpdateCards());
        m_Previous_Button.RegisterCallback<ClickEvent>(evt => UpdateCards());
        m_CardNames = m_root.Query<LabelAutoFit>("CardName_Text").ToList().ToArray();
        m_PlayButtons = m_root.Query<Button>("Play_Button").ToList().ToArray();
        m_EditButtons = m_root.Query<Button>("Edit_Button").ToList().ToArray();
        for (int i = 0; i < 3; i++)
        {
            int j = i;
            m_PlayButtons[i].RegisterCallback<ClickEvent>(evt => LoadLevel(j + m_index));
            m_EditButtons[i].RegisterCallback<ClickEvent>(evt => EditLevel(j + m_index));
        }
        LoadLevels(); 
        UpdateCards();
    }

    private void LoadLevel(int index)
    {
        StartCoroutine(LoadLevelRoutine(index));
    }
    private void EditLevel(int index)
    {
        StartCoroutine(EditLevelRoutine(index));
    }
    private void UpdateCards()
    {
        StartCoroutine("UpdateText0");
        StartCoroutine("UpdateText1");
        StartCoroutine("UpdateText2");
        m_EditButtons[0].style.display = m_index < m_resourceLevels.Length ? DisplayStyle.None : DisplayStyle.Flex;
        m_EditButtons[1].style.display = m_index+1 < m_resourceLevels.Length ? DisplayStyle.None : DisplayStyle.Flex;
        m_EditButtons[2].style.display = m_index+2 < m_resourceLevels.Length ? DisplayStyle.None : DisplayStyle.Flex;
    }
    IEnumerator UpdateText0()
    {
        m_CardNames[0].text = m_index < m_resourceLevels.Length ? m_resourceLevels[m_index].m_name : m_userLevels[m_index - m_resourceLevels.Length].m_name;
        m_CardNames[0].UpdateFontSize();
        yield return new WaitForFixedUpdate();
        m_CardNames[0].UpdateFontSize();
    }
    IEnumerator UpdateText1()
    {
        m_CardNames[1].text = m_index + 1 < m_resourceLevels.Length ? m_resourceLevels[m_index + 1].m_name : m_userLevels[m_index + 1 - m_resourceLevels.Length].m_name;
        m_CardNames[1].UpdateFontSize();
        yield return new WaitForFixedUpdate();
        m_CardNames[1].UpdateFontSize();
    }
    IEnumerator UpdateText2()
    {
        m_CardNames[2].text = m_index + 2 < m_resourceLevels.Length ? m_resourceLevels[m_index + 2].m_name : m_userLevels[m_index + 2 - m_resourceLevels.Length].m_name;
        m_CardNames[2].UpdateFontSize();
        yield return new WaitForFixedUpdate();
        m_CardNames[2].UpdateFontSize();
    }
    private void LoadLevels()
    {
        string folderPath = Application.persistentDataPath + "/Levels";
        string[] filePaths = Directory.GetFiles(folderPath);
        string levelString;
        m_userLevels = new LevelSave[filePaths.Length];

        for (int i = 0; i < filePaths.Length;i++)
        {
            string filePath = filePaths[i];
            using (StreamReader reader = new StreamReader(filePath))
            {
                string data = reader.ReadToEnd();
                levelString = data;
            }
            if (levelString == "") return;
            LevelSave save = JsonUtility.FromJson<LevelSave>(levelString);
            save.m_background = null;
            save.m_forground = null;
            m_userLevels[i] = save;
        }

        TextAsset[] files = Resources.LoadAll<TextAsset>("Levels");
        m_resourceLevels = new LevelSave[files.Length];
        for (int i = 0; i < files.Length; i++)
        {
            LevelSave save = JsonUtility.FromJson<LevelSave>(files[i].text);
            save.m_background = null;
            save.m_forground = null;
            m_resourceLevels[i] = save;
        }
    }

    private IEnumerator LoadLevelRoutine(int index)
    {
        yield return SceneManager.LoadSceneAsync("World_Scene",LoadSceneMode.Additive);
        GameObject world = GameObject.Find("World");
        WorldLoader loader = world.GetComponent<WorldLoader>();
        if(index < m_resourceLevels.Length)
        {
            loader.LoadLevel(index,"", true, true);
            loader.LoadRobot(index,"", true);
        }
        else
        {
            loader.LoadLevel(index - m_resourceLevels.Length,m_userLevels[index - m_resourceLevels.Length].m_name, false, true);
            loader.LoadRobot(index - m_resourceLevels.Length, m_userLevels[index - m_resourceLevels.Length].m_name, false);
        }
        yield return new WaitForFixedUpdate();
        GameObject.Find("UserInterface").GetComponent<UIController>().ShowInfoScreen();
        yield return SceneManager.UnloadSceneAsync("MenueScene");
    }
    private IEnumerator EditLevelRoutine(int index)
    {
        yield return SceneManager.LoadSceneAsync("LevelEditorScene", LoadSceneMode.Additive);
        GameObject world = GameObject.Find("SaveLoadSystem");
        LevelSaveLoadSystem loader = world.GetComponent<LevelSaveLoadSystem>();
        yield return new WaitForFixedUpdate();
        loader.Load(m_userLevels[index - m_resourceLevels.Length].m_name);
        yield return SceneManager.UnloadSceneAsync("MenueScene");
    }
}

