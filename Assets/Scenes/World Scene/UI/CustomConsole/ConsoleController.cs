using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
    private List<string> m_messages = new List<string>();

    private List <string> m_messagesqueue = new List<string>();
    private List<string> m_authorqueue = new List<string>();
    private List<string> m_timequeue = new List<string>();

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

    public void Update()
    {
        while(m_authorqueue.Count > 0)
        {
            VisualElement conmessage = m_consoleMessage.Instantiate();
            Label ctime = conmessage.Q<Label>("Time");
            Label cauthor = conmessage.Q<Label>("Author");
            Label cmessage = conmessage.Q<Label>("Message");
            ctime.text = m_timequeue[0];
            cauthor.text = m_authorqueue[0] + ":";
            cmessage.text = m_messagesqueue[0];
            m_consolMessageContainer.Add(conmessage);
            m_messages.Add(m_messagesqueue[0]);
            m_authorqueue.RemoveAt(0);
            m_messagesqueue.RemoveAt(0);
            m_timequeue.RemoveAt(0);
        }
    }

    public void Clear()
    {
        m_consolMessageContainer.Clear();
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Log(string author, string message)
    {
        m_authorqueue.Add(author);
        m_messagesqueue.Add(message);
        //DateTime time = System.DateTime.Now;         "[" + time.Hour + ":" + time.Minute + "]";
        m_timequeue.Add("[" + LevelExecuter.ACTIVE_TICK + "]");
    }

    public bool ContainsText(string text)
    {
        return m_messages.Contains(text);
    }
}
