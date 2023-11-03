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
    private Button m_menuButton;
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
        m_menuButton = m_screen.Q<Button>("FailFinMenuButton");
        m_menuButton.clicked += BackToMenu;
        m_levelText = m_screen.Q<Label>("LevelText");
    }
    
    public void LevelFailed()
    {
        m_screen.style.display = DisplayStyle.Flex;
        m_finishedLabel.style.display = DisplayStyle.None;
        m_failedLabel.style.display = DisplayStyle.Flex;
        m_levelText.text = WorldLoader.Instance.m_levelEndText;
    }
    public void LevelFinished()
    {
        m_screen.style.display = DisplayStyle.Flex;
        m_finishedLabel.style.display = DisplayStyle.Flex;
        m_failedLabel.style.display = DisplayStyle.None;
        m_levelText.text = WorldLoader.Instance.m_levelEndText;
    }
    private void CloseScreen()
    {
        m_screen.style.display = DisplayStyle.None;
    }
    private void BackToMenu()
    {
        LevelExecuter.Instance.StopLevel();
        Destroy(GameObject.Find("WorldManager"));
        SceneManager.LoadScene("MenuScene");
    }
}
