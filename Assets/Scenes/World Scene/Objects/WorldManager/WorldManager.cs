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

    private void Awake()
    {
        GameObject[] managers = GameObject.FindGameObjectsWithTag("WorldManager");
        if (managers.Length > 1)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

    }

    public void SwitchToCodingScene(Robot codedrobot)
    {
        StartCoroutine(ISwitchToCodeScene(codedrobot));
    }
    IEnumerator ISwitchToCodeScene(Robot codedrobot)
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
        yield return null;
        yield return SceneManager.LoadSceneAsync("Coding_Scene");
        yield return new WaitForFixedUpdate();
        if (codedrobot.m_savedProgramm != "")
        {
            SaveLoadSystem saveLoadSystem = GameObject.Find("Compiler/SaveLoadSystem").GetComponent<SaveLoadSystem>();
            saveLoadSystem.m_loadString = codedrobot.m_savedProgramm;
            saveLoadSystem.load();
        }
        BlockPicker picker = GameObject.Find("User Interface").GetComponent<BlockPicker>();
        foreach (string s in m_robot.m_components)
        {
            if(s != "None" && s != "")
            {
                picker.m_flagsDic.Add(s, true);
            }
        }
        yield return new WaitForFixedUpdate();
        picker.loadSubCategory(0);
        picker.loadSubCategory(1);
    }

    public void SwitchToWorldScene(Programm codedproagramm, string savedProgramm)
    {
        StartCoroutine(ISwitchToWorldScene(codedproagramm, savedProgramm));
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
        GameObject.Find("World").GetComponent<WorldLoader>().LoadLevel(m_levelIndex, m_levelName,m_levelResourceLevel);
    }
}