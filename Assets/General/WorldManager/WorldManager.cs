using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VisualScripting;

public class WorldManager : MonoBehaviour
{
    public Robot m_robot;
    public int m_levelIndex;
    public string m_levelName;
    public bool m_levelResourceLevel;
    private bool fromLevel;

    private void Awake()
    {
        GameObject[] managers = GameObject.FindGameObjectsWithTag("WorldManager");
        if (managers.Length > 1)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    public void SwitchToCodingScene(Robot codedrobot, bool inLevel)
    {
        fromLevel = inLevel;
        if (fromLevel)
        {
            StartCoroutine(ISwitchToCodeSceneFromLevel(codedrobot));
        }
        else
        {
            StartCoroutine(ISwitchToCodeSceneFromEditor(codedrobot));
        }

    }
    IEnumerator ISwitchToCodeSceneFromEditor(Robot codedrobot)
    {
        m_robot = codedrobot;
        Transform robots = GameObject.Find("Robots").transform;
        Transform preserve = transform.GetChild(0);
        int c = robots.childCount - 1;
        for (int i = c; i > -1; i--)
        {
            robots.GetChild(i).gameObject.SetActive(false);
            robots.GetChild(i).parent = preserve;
        }
        Transform levelEditor = GameObject.Find("LevelEditor").transform;
        levelEditor.gameObject.SetActive(false);
        levelEditor.parent = transform;
        Transform world = GameObject.Find("World").transform;
        world.gameObject.SetActive(false);
        world.parent = transform;
        yield return SceneManager.LoadSceneAsync("Coding_Scene");
        yield return new WaitForFixedUpdate();
        if (codedrobot.m_savedProgramm != "")
        {
            SaveLoadSystem saveLoadSystem = GameObject.Find("Converter/SaveLoadSystem").GetComponent<SaveLoadSystem>();
            saveLoadSystem.m_loadString = codedrobot.m_savedProgramm;
            saveLoadSystem.load();
        }
        BlockPicker picker = GameObject.Find("User Interface").GetComponent<BlockPicker>();
        yield return new WaitForFixedUpdate();
        picker.m_flagsDic.Add("Level", true);
        picker.Init();
    }
    IEnumerator ISwitchToCodeSceneFromLevel(Robot codedrobot)
    {
        m_robot = codedrobot;
        Transform robots = GameObject.Find("Robots").transform;
        Transform preserve = transform.GetChild(0);
        int c = robots.childCount-1;
        for (int i = c; i > -1; i--)
        {
            robots.GetChild(i).gameObject.SetActive(false);
            robots.GetChild(i).parent = preserve;
        }
        yield return SceneManager.LoadSceneAsync("Coding_Scene");
        yield return new WaitForFixedUpdate();
        if (codedrobot.m_savedProgramm != "")
        {
            SaveLoadSystem saveLoadSystem = GameObject.Find("Converter/SaveLoadSystem").GetComponent<SaveLoadSystem>();
            saveLoadSystem.m_loadString = codedrobot.m_savedProgramm;
            saveLoadSystem.load();
        }
        BlockPicker picker = GameObject.Find("User Interface").GetComponent<BlockPicker>();
        picker.m_flagsDic.Add("Robot", true);
        foreach (string s in m_robot.m_components)
        {
            if(s != "None" && s != "")
            {
                picker.m_flagsDic.Add(s, true);
            }
        }
        yield return new WaitForFixedUpdate();
        picker.Init();
    }

    public void SwitchToWorldScene(Programm codedproagramm, string savedProgramm)
    {
        if (fromLevel)
        {
            StartCoroutine(ISwitchToWorldScene(codedproagramm, savedProgramm));
        }
        else
        {
            StartCoroutine(ISwitchToEditorScene(codedproagramm, savedProgramm));
        }
        
    }
    IEnumerator ISwitchToEditorScene(Programm codedproagramm, string savedProgramm)
    {
        yield return SceneManager.LoadSceneAsync("LevelEditorScene");
        Transform robots = GameObject.Find("Robots").transform;
        Transform preserve = transform.GetChild(0);
        int c = preserve.childCount - 1;
        for (int i = c; i > -1; i--)
        {
            preserve.GetChild(i).gameObject.SetActive(true);
            preserve.GetChild(i).parent = robots;
        }
        Destroy(GameObject.Find("LevelEditor"));
        Destroy(GameObject.Find("World"));
        Transform levelEditor = transform.GetChild(1);
        Transform world = transform.GetChild(2);
        levelEditor.gameObject.SetActive(true);
        levelEditor.parent = null;
        SceneManager.MoveGameObjectToScene(levelEditor.gameObject,SceneManager.GetActiveScene());
        world.gameObject.SetActive(true);
        world.parent = null;
        SceneManager.MoveGameObjectToScene(world.gameObject, SceneManager.GetActiveScene());
        LevelEditor editor = levelEditor.GetComponent<LevelEditor>();
        LevelEditorMaschine editorMaschine = levelEditor.GetComponent<LevelEditorMaschine>();
        LevelSaveLoadSystem saveLoadSystem = GameObject.Find("SaveLoadSystem").GetComponent<LevelSaveLoadSystem>();
        saveLoadSystem.m_editor = editor;
        saveLoadSystem.m_robotEditor = levelEditor.GetComponent<RobotEditor>();
        GameObject.Find("User Interface").GetComponent<New_PopUp_Controller>().m_levelEditor = editor;
        EditorToolsInterfaceController iterface = GameObject.Find("User Interface").GetComponent<EditorToolsInterfaceController>();
        iterface.Init();
        iterface.m_levelEditorMaschine = editorMaschine;
        iterface.m_robotEditor = levelEditor.GetComponent<RobotEditor>();
        iterface.setLevelTexts(editor.m_startText, editor.m_endText);
        levelEditor.GetComponent<RobotEditor>().Start();
        editor.m_camera = Camera.main;
        m_robot.setProgramm(codedproagramm);
        m_robot.m_savedProgramm = savedProgramm;
        Camera.main.transform.position = new Vector3(editor.m_width / 2, editor.m_height / 2, Camera.main.transform.position.z);
    }
    IEnumerator ISwitchToWorldScene(Programm codedproagramm,string savedProgramm)
    {
        yield return SceneManager.LoadSceneAsync("World_Scene");
        Transform robots = GameObject.Find("Robots").transform;
        Transform preserve = transform.GetChild(0);
        int c = preserve.childCount-1;
        for (int i = c; i > -1; i--)
        {
            preserve.GetChild(i).gameObject.SetActive(true);
            preserve.GetChild(i).parent = robots;
        }
        m_robot.setProgramm(codedproagramm);
        m_robot.m_savedProgramm = savedProgramm;
        GameObject.Find("World").GetComponent<WorldLoader>().LoadLevel(m_levelIndex, m_levelName,m_levelResourceLevel,true);
    }

    public void ResetWorld()
    {
        GameObject.Find("World").GetComponent<WorldLoader>().LoadLevel(m_levelIndex, m_levelName, m_levelResourceLevel,false);
    }
}