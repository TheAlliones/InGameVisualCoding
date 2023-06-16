using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{

    private UIDocument m_document;
    private VisualElement m_root;
    private Button m_startButton;
    private Button m_stopButton;
    private Slider m_sptslider;
    private Button m_backButton;

    void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_sptslider = m_root.Q<Slider>("SecondsPerTickSlider");
        m_sptslider.RegisterCallback<ChangeEvent<float>>(OnSliderChange);
        m_sptslider.value = ProgrammExecuter.getSecPerTick();
        m_backButton = m_root.Q<Button>("Back_Button");
        m_backButton.RegisterCallback<ClickEvent>(evt => BackToMenu());
        m_startButton = m_root.Q<Button>("Start_Button");
        m_stopButton = m_root.Q<Button>("Stop_Button");
        m_startButton.RegisterCallback<ClickEvent>(evt => StartRobots());
        m_stopButton.RegisterCallback<ClickEvent>(evt => StopRobots());
    }

    private void StartRobots()
    {
        Utils.world.Reset();
        Transform robots = GameObject.Find("Robots").transform;
        for(int i = 0; i < robots.childCount; i++)
        {
            robots.GetChild(i).GetComponent<RobotController>().StartRobot();
        }
    }
    private void StopRobots()
    {
        Transform robots = GameObject.Find("Robots").transform;
        for (int i = 0; i < robots.childCount; i++)
        {
            robots.GetChild(i).GetComponent<RobotController>().StopRobot();
        }
    }

    private void BackToMenu()
    {
        Destroy(GameObject.Find("WorldManager"));
        SceneManager.LoadScene("MenuScene");
    }

    private void OnSliderChange(ChangeEvent<float> evt)
    {
        ProgrammExecuter.setSecPerTick(evt.newValue);
    }

}
