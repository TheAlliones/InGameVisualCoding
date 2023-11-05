using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using VisualScripting;

public class ConsoleController : MonoBehaviour
{
    private UIDocument m_document;
    private VisualElement m_root;
    private ScrollView m_consolMessageContainer;
    private VisualElement m_consol;
    private Button m_clearButton;

    public VisualTreeAsset m_consoleMessage;
    private List<string> messages = new List<string>();

    void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_consolMessageContainer = m_root.Q<ScrollView>("ConsolMessageContainer");
        m_clearButton = m_root.Q<Button>("Clear_Button");
        m_consol = m_root.Q("CustomConsole");
        m_clearButton.clicked += Clear;
        Utils.console = this;
    }

    public void Clear()
    {
        m_consolMessageContainer.Clear();
    }

    public void Log(string author, string message)
    {
        VisualElement conmessage = m_consoleMessage.Instantiate();
        Label ctime = conmessage.Q<Label>("Time");
        Label cauthor = conmessage.Q<Label>("Author");
        Label cmessage = conmessage.Q<Label>("Message");
        DateTime time = System.DateTime.Now;
        //ctime.text = "[" + time.Hour + ":" + time.Minute + "]";
        ctime.text = "[" + LevelExecuter.ACTIVE_TICK + "]";
        cauthor.text = author + ":";
        cmessage.text = message;
        m_consolMessageContainer.Add(conmessage);
        messages.Add(message);
    }

    public bool ContainsText(string text)
    {
        return messages.Contains(text);
    }
}
