using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class FailFinController : MonoBehaviour
{
    public static FailFinController Instance;
    private UIDocument m_document;
    private VisualElement m_screen;
    private Label m_finishedLabel;
    private Label m_failedLabel;
    private Label m_levelText;
    private Button m_levelButton;
    private Button m_menueButton;

    private int m_levelFailedFinished = 0;
    private void Start()
    {
        Instance = this;
        m_document = GetComponent<UIDocument>();
        m_screen = m_document.rootVisualElement.Q("FailedFinUI");
        m_screen.style.display = DisplayStyle.None;
        m_finishedLabel = m_screen.Q<Label>("FinishedText");
        m_failedLabel = m_screen.Q<Label>("FailedText");
        m_finishedLabel.style.display = DisplayStyle.None;
        m_failedLabel.style.display = DisplayStyle.None;
        m_levelButton = m_screen.Q<Button>("FailFinLevelButton");
        m_levelButton.clicked += CloseScreen;
        m_menueButton = m_screen.Q<Button>("FailFinMenueButton");
        m_menueButton.clicked += BackToMenue;
        m_levelText = m_screen.Q<Label>("LevelText");
    }

    private void Update()
    {
        if(m_levelFailedFinished > 0)
        {
            if(m_levelFailedFinished == 1)
            {
                m_screen.style.display = DisplayStyle.Flex;
                m_finishedLabel.style.display = DisplayStyle.None;
                m_failedLabel.style.display = DisplayStyle.Flex;
                m_levelText.style.display = DisplayStyle.None;
                m_levelText.text = WorldLoader.Instance.m_levelEndText;
                m_menueButton.style.display = DisplayStyle.None;
                m_levelFailedFinished = 0;
            }
            else
            {
                m_screen.style.display = DisplayStyle.Flex;
                m_finishedLabel.style.display = DisplayStyle.Flex;
                m_failedLabel.style.display = DisplayStyle.None;
                m_levelText.style.display = DisplayStyle.Flex;
                m_levelText.text = WorldLoader.Instance.m_levelEndText;
                m_menueButton.style.display = DisplayStyle.Flex;
                m_levelFailedFinished = 0;
            }
        }
    }



    public void LevelFailed()
    {
        m_levelFailedFinished = 1;
    }
    public void LevelFinished()
    {
        m_levelFailedFinished = 2;
    }
    private void CloseScreen()
    {
        m_screen.style.display = DisplayStyle.None;
    }
    private void BackToMenue()
    {
        LevelExecuter.Instance.StopLevel();
        Destroy(GameObject.Find("WorldManager"));
        SceneManager.LoadScene("MenueScene");
    }
}
