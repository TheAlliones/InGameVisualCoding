using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VisualScripting;

public class WorldManager : MonoBehaviour
{
    public Robot m_robot;

    public GameObject m_robotPrefab;

    private void Awake()
    {
        GameObject[] managers = GameObject.FindGameObjectsWithTag("WorldManager");
        if (managers.Length > 1)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);

    }

    private void Start()
    {
        GameObject g = Instantiate(m_robotPrefab);
        Transform robots = GameObject.Find("Robots").transform;
        g.transform.parent = robots;
    }

    public void SwitchToCodingScene(Robot codedrobot)
    {
        StartCoroutine(ISwitchToCodeScene(codedrobot));
    }
    IEnumerator ISwitchToCodeScene(Robot codedrobot)
    {
        m_robot = codedrobot;
        m_robot.transform.position = Vector3.zero;
        m_robot.transform.rotation = new Quaternion(0,0,0,0);
        Transform robots = GameObject.Find("Robots").transform;
        Transform preserve = transform.GetChild(0);
        for (int i = 0; i < robots.childCount; i++)
        {
            robots.GetChild(i).gameObject.SetActive(false);
            robots.GetChild(i).parent = preserve;
        }
        SceneManager.LoadScene("Coding_Scene");
        yield return new WaitForSeconds(0.02f);
        if (codedrobot.m_savedProgramm != "")
        {
            SaveLoadSystem saveLoadSystem = GameObject.Find("Compiler/SaveLoadSystem").GetComponent<SaveLoadSystem>();
            saveLoadSystem.m_loadString = codedrobot.m_savedProgramm;
            saveLoadSystem.load();
        }
    }

    public void SwitchToWorldScene(Programm codedproagramm, string savedProgramm)
    {
        StartCoroutine(ISwitchToWorldScene(codedproagramm, savedProgramm));
    }

    IEnumerator ISwitchToWorldScene(Programm codedproagramm,string savedProgramm)
    {
        SceneManager.LoadScene("World_Scene");
        yield return new WaitForSeconds(0.02f);
        Transform robots = GameObject.Find("Robots").transform;
        Transform preserve = transform.GetChild(0);
        for (int i = 0; i < preserve.childCount; i++)
        {
            preserve.GetChild(i).gameObject.SetActive(true);
            preserve.GetChild(i).parent = robots;
        }
        m_robot.setProgramm(codedproagramm);
        m_robot.m_savedProgramm = savedProgramm;
    }
}