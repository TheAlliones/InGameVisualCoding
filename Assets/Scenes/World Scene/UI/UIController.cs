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
    private LevelExecuter m_levelExecuter;
    private Button m_infoButton;
    private VisualElement m_infoScreen;
    private Label m_infoScreenName;
    private Label m_infoScreenText;
    private Button m_infoScreenButton;

    void Start()
    {
        m_levelExecuter = GameObject.Find("World").GetComponent<LevelExecuter>();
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
        m_infoButton = m_root.Q<Button>("Info_Button");
        m_infoButton.RegisterCallback<MouseUpEvent>(evt => ShowInfoScreen());
        m_infoScreen = m_root.Q("InfoScreen");
        m_infoScreenName = m_infoScreen.Q<Label>("LevelName");
        m_infoScreenText = m_infoScreen.Q<Label>("LevelText");
        m_infoScreenButton = m_infoScreen.Q<Button>("GoButton");
        m_infoScreenButton.RegisterCallback<MouseUpEvent>(evt => m_infoScreen.style.display = DisplayStyle.None);
        m_infoScreen.style.display = DisplayStyle.None;
    }

    private void StartRobots()
    {
        m_levelExecuter.StartLevel();
    }
    private void StopRobots()
    {
        m_levelExecuter.StopLevel();
    }
    private void BackToMenu()
    {
        LevelExecuter.Instance.StopLevel();
        Destroy(GameObject.Find("WorldManager"));
        SceneManager.LoadScene("MenueScene");
    }
    private void OnSliderChange(ChangeEvent<float> evt)
    {
        ProgrammExecuter.setSecPerTick(evt.newValue);
    }

    public void ShowInfoScreen()
    {
        m_infoScreen.style.display = DisplayStyle.Flex;
        m_infoScreenName.text = WorldLoader.Instance.m_levelName;
        m_infoScreenText.text = WorldLoader.Instance.m_levelStartText;
    }
}
