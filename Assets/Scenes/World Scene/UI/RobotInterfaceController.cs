using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RobotInterfaceController : MonoBehaviour
{
    private Robot m_robot;
    private RobotController m_robotController;
    private UIDocument m_document;
    private VisualElement m_root;
    private VisualElement m_interface;
    private VisualElement m_statusIndicator;
    private Button m_closeButton;
    private TextField m_nameTextField;
    private Button m_startButton;
    private Button m_stopButton;
    private Button m_codeButton;
    public Color[] m_statesColors;
    public ProgrammState m_state;

    private void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_interface = m_root.Q("RobotInterface");
        m_interface.style.display = DisplayStyle.None;
        m_closeButton = m_interface.Q<Button>("CloseButton");
        m_closeButton.clicked += Close;
        m_nameTextField = m_interface.Q<TextField>("NameTextField");
        m_nameTextField.RegisterValueChangedCallback(changeName);
        m_startButton = m_interface.Q<Button>("Start_Button");
        m_stopButton = m_interface.Q<Button>("Stop_Button");
        m_codeButton = m_interface.Q<Button>("Code_Button");
        m_startButton.clicked += StartRobot;
        m_stopButton.clicked += StopRobot;
        m_codeButton.clicked += CodeRobot;
        m_statusIndicator = m_interface.Q("StatusIndicator");

    }

    private void Update()
    {
        if (m_robot != null)
        {
            m_state = m_robot.getState();
            m_statusIndicator.style.backgroundColor = m_statesColors[(int)m_state];
        }
        else
        {
            if(GameObject.Find("Robots").transform.childCount > 0)
            {
                OpenForRobot(GameObject.Find("Robots").transform.GetChild(0).GetComponent<RobotController>());
            }
        }
    }


    public void OpenForRobot(RobotController robotC)
    {
        m_robot = robotC.m_robot;
        m_robotController = robotC;
        m_interface.style.display = DisplayStyle.Flex;
        m_nameTextField.SetValueWithoutNotify(m_robot.m_name);
    }



    private void StartRobot()
    {
        m_robotController.StartRobot();
    }
    private void StopRobot()
    {
        m_robotController.StopRobot();
    }
    private void CodeRobot()
    {
        if (m_robot.m_executer.m_running)
        {
            return;
        }
        m_robotController.Code();
    }


    private void changeName(ChangeEvent<string> evt)
    {
        m_robot.m_name = evt.newValue;
    }

    private void Close()
    {
        m_interface.style.display = DisplayStyle.None;
        m_robot = null;
        m_robotController = null;
    }
}
