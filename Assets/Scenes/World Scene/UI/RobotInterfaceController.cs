using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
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
    private VisualElement m_savePopUp;
    private VisualElement m_loadPopUp;
    private Button m_closeButton;
    private TextFieldAutoFit m_nameTextField;
    private Button m_codeButton;
    private Button m_saveButton;
    private Button m_loadButton;
    private Button m_saveCloseButton;
    private Button m_loadCloseButton;
    private Button m_saveSaveButton;
    private Button m_loadLoadButton;
    private Button m_saveSaveOverrideButton;
    private TextField m_saveNameField;
    private DropdownField m_loadDropDown;
    private DropdownField m_movmentComponentDropDown;
    private DropdownField m_sensor1DropDown;
    private DropdownField m_sensor2DropDown;
    private DropdownField m_tool1DropDown;
    private DropdownField m_tool2DropDown;
    private DropdownField m_tool3DropDown;

    public Color[] m_statesColors;
    public ProgrammState m_state;
    public string[] m_movmentComponentsNames;
    public GameObject[] m_movmentComponents;
    public string[] m_sensorComponentsNames;
    public GameObject[] m_sensorComponents;
    public string[] m_toolComponentsNames;
    public GameObject[] m_toolComponents;

    private Dictionary<string, GameObject> m_stringComponentDic;

    private void Start()
    {
        m_stringComponentDic = new Dictionary<string, GameObject>();
        for(int i = 0; i < m_movmentComponentsNames.Length; i++)
        {
            m_stringComponentDic.Add(m_movmentComponentsNames[i], m_movmentComponents[i]);
        }
        for (int i = 0; i < m_sensorComponentsNames.Length; i++)
        {
            m_stringComponentDic.Add(m_sensorComponentsNames[i], m_sensorComponents[i]);
        }
        for (int i = 0; i < m_toolComponentsNames.Length; i++)
        {
            m_stringComponentDic.Add(m_toolComponentsNames[i], m_toolComponents[i]);
        }
        if (!Directory.Exists(Application.persistentDataPath + "/Robots"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/Robots");
        }
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_interface = m_root.Q("RobotInterface");
        m_interface.style.display = DisplayStyle.None;
        m_savePopUp = m_root.Q("SaveRobotPopUp");
        m_savePopUp.style.display = DisplayStyle.None;
        m_loadPopUp = m_root.Q("LoadRobotPopUp");
        m_loadPopUp.style.display = DisplayStyle.None;
        m_closeButton = m_interface.Q<Button>("CloseButton");
        m_closeButton.clicked += Close;
        m_nameTextField = m_interface.Q<TextFieldAutoFit>("NameTextField");
        m_nameTextField.RegisterValueChangedCallback(changeName);
        m_statusIndicator = m_interface.Q("StatusIndicator");
        m_codeButton = m_interface.Q<Button>("Code_Button");
        m_codeButton.clicked += CodeRobot;
        m_saveButton = m_interface.Q<Button>("Save_Robot_Button");
        m_saveButton.clicked += OpenSave;
        m_saveCloseButton = m_savePopUp.Q<Button>("SP_CloseButton");
        m_saveCloseButton.RegisterCallback<ClickEvent>(evt => m_savePopUp.style.display = DisplayStyle.None);
        m_loadCloseButton = m_loadPopUp.Q<Button>("LP_CloseButton");
        m_loadCloseButton.RegisterCallback<ClickEvent>(evt => m_loadPopUp.style.display = DisplayStyle.None);
        m_saveSaveButton = m_savePopUp.Q<Button>("SP_SaveButton");
        m_saveSaveButton.RegisterCallback<ClickEvent>(evt => Save(false));
        m_saveSaveOverrideButton = m_savePopUp.Q<Button>("SP_SaveOverrideButton");
        m_saveSaveOverrideButton.RegisterCallback<ClickEvent>(evt => Save(true));
        m_saveNameField = m_savePopUp.Q<TextField>("SP_NameTextField");
        m_saveNameField.RegisterValueChangedCallback(evt => m_saveSaveOverrideButton.style.display = DisplayStyle.None);
        m_saveSaveOverrideButton.style.display = DisplayStyle.None;
        m_loadButton = m_interface.Q<Button>("Load_Robot_Button");
        m_loadButton.clicked += OpenLoad;
        m_loadDropDown = m_loadPopUp.Q<DropdownField>("LP_DropDown");
        m_loadLoadButton = m_loadPopUp.Q<Button>("LP_LoadButton");
        m_loadLoadButton.clicked += LoadRobot;
        m_movmentComponentDropDown = m_interface.Q<DropdownField>("MovmentDropDown");
        m_movmentComponentDropDown.RegisterCallback<MouseDownEvent>(evt => UpdateComponentDropDown(0));
        m_movmentComponentDropDown.RegisterValueChangedCallback(v => UpdateRobotComponents(0,v.newValue));
        m_sensor1DropDown = m_interface.Q<DropdownField>("Sensor1DropDown");
        m_sensor1DropDown.RegisterCallback<MouseDownEvent>(evt => UpdateComponentDropDown(1));
        m_sensor1DropDown.RegisterValueChangedCallback(v => UpdateRobotComponents(1,v.newValue));
        m_sensor2DropDown = m_interface.Q<DropdownField>("Sensor2DropDown");
        m_sensor2DropDown.RegisterCallback<MouseDownEvent>(evt => UpdateComponentDropDown(2));
        m_sensor2DropDown.RegisterValueChangedCallback(v => UpdateRobotComponents(2,v.newValue));
        m_tool1DropDown = m_interface.Q<DropdownField>("Tool1DropDown");
        m_tool1DropDown.RegisterCallback<MouseDownEvent>(evt => UpdateComponentDropDown(3));
        m_tool1DropDown.RegisterValueChangedCallback(v => UpdateRobotComponents(3,v.newValue));
        m_tool2DropDown = m_interface.Q<DropdownField>("Tool2DropDown");
        m_tool2DropDown.RegisterCallback<MouseDownEvent>(evt => UpdateComponentDropDown(4));
        m_tool2DropDown.RegisterValueChangedCallback(v => UpdateRobotComponents(4,v.newValue));
        m_tool3DropDown = m_interface.Q<DropdownField>("Tool3DropDown");
        m_tool3DropDown.RegisterCallback<MouseDownEvent>(evt => UpdateComponentDropDown(5));
        m_tool3DropDown.RegisterValueChangedCallback(v => UpdateRobotComponents(5,v.newValue));
    }

    private void Update()
    {
        if (m_robot != null)
        {
            m_state = m_robot.getState();
            m_statusIndicator.style.backgroundColor = m_statesColors[(int)m_state];
        }
    }
    public void OpenForRobot(RobotController robotC)
    {
        m_robot = robotC.m_robot;
        m_robotController = robotC;
        m_interface.style.display = DisplayStyle.Flex;
        if (m_robot)
        {
            StartCoroutine("UpdateNameTextField");
            UpdateComponentDropDown(-1);
        }
        else
        {
            m_nameTextField.SetValueWithoutNotify("Robot");
        }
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
    private void OpenSave()
    {
        m_savePopUp.style.display = DisplayStyle.Flex;
        m_saveSaveOverrideButton.style.display = DisplayStyle.None;
        m_saveNameField.value = m_nameTextField.value;
    }
    private void Save(bool over)
    {
        string filePath = Application.persistentDataPath + "/Robots/" + m_saveNameField.value + ".dat";
        if (File.Exists(filePath))
        {
            if (over)
            {
                SaveRobot();
            }
            else
            {
                m_saveSaveOverrideButton.style.display = DisplayStyle.Flex;
            }
        }
        else
        {
            SaveRobot();
        }
    }
    private void SaveRobot()
    {
        RobotSave save = new RobotSave();
        save.m_name = m_robot.m_name;
        save.m_saveProgramm = m_robot.m_savedProgramm;
        save.m_components = m_robot.m_components;
        string saveString = JsonUtility.ToJson(save);
        string filePath = Application.persistentDataPath + "/Robots/" + m_saveNameField.value + ".dat";
        File.WriteAllText(filePath, saveString);
        m_saveSaveOverrideButton.style.display = DisplayStyle.None;
        m_savePopUp.style.display = DisplayStyle.None;
    }
    private void OpenLoad()
    {
        if (m_robot.m_executer.m_running)
        {
            m_loadPopUp.style.display = DisplayStyle.None;
            Utils.console.Log("System", "Can't Load Robot is Active!");
            return;
        }
        m_loadPopUp.style.display = DisplayStyle.Flex;

        string folderPath = Application.persistentDataPath + "/Robots";
        string[] filePaths = Directory.GetFiles(folderPath);
        List<string> names = filePaths.Select(element => Path.GetFileNameWithoutExtension(element)).ToList();
        m_loadDropDown.choices = names;
    }
    private void LoadRobot()
    {
        if (m_robot.m_executer.m_running)
        {
            m_loadPopUp.style.display = DisplayStyle.None;
            Utils.console.Log("System", "Can't Load! Robot is Active!");
            return;
        }
        string filePath = Application.persistentDataPath + "/Robots/" + m_loadDropDown.value + ".dat";
        if (!File.Exists(filePath))
        {
            return;
        }
        string saveString;
        using (StreamReader reader = new StreamReader(filePath))
        {
            string data = reader.ReadToEnd();
            saveString = data;
        }
        if (saveString == "") return;
        RobotSave save = JsonUtility.FromJson<RobotSave>(saveString);
        m_robot.ResetRobot();
        m_robot.m_name = save.m_name;
        m_robot.m_savedProgramm = save.m_saveProgramm;
        m_robot.m_components = save.m_components;
        StartCoroutine("UpdateNameTextField");
        m_robot.setProgramm(Converter.ConvertProgrammOnSave(JsonUtility.FromJson<SaveProgramm>(save.m_saveProgramm)));
        m_robot.ResetRobot();
        UpdateComponentDropDown(-1);
        m_loadPopUp.style.display = DisplayStyle.None;
    }
    private IEnumerator UpdateNameTextField()
    {
        m_nameTextField.value = m_robot.m_name;
        yield return new WaitForFixedUpdate();
        m_nameTextField.UpdateFontSize();
    }
    private void UpdateComponentDropDown(int index)
    {
        if (index == -1)
        {
            m_movmentComponentDropDown.value = m_robot.m_components[0];
            UpdateComponentDropDown(0);
            m_sensor1DropDown.value = m_robot.m_components[1];
            UpdateComponentDropDown(1);
            m_sensor2DropDown.value = m_robot.m_components[2];
            UpdateComponentDropDown(2);
            m_tool1DropDown.value = m_robot.m_components[3];
            UpdateComponentDropDown(3);
            m_tool2DropDown.value = m_robot.m_components[4];
            UpdateComponentDropDown(4);
            m_tool3DropDown.value = m_robot.m_components[5];
            UpdateComponentDropDown(5);
        }
        else
        {
            List<string> l = new List<string>(); ;
            switch (index)
            {
                case 0:
                    if (m_robot.m_components[0] != "None")
                    {
                        l.Add("None");
                    }
                    foreach (string s in m_movmentComponentsNames)
                    {
                        if (m_robot.m_components[0] != s)
                        {
                            l.Add(s);
                        }
                    }
                    m_movmentComponentDropDown.choices = l;
                    break;
                case 1:
                    if (m_robot.m_components[1] != "None")
                    {
                        l.Add("None");
                    }
                    foreach (string s in m_sensorComponentsNames)
                    {
                        if (m_robot.m_components[1] != s && m_robot.m_components[2] != s)
                        {
                            l.Add(s);
                        }
                    }
                    m_sensor1DropDown.choices = l;
                    break;
                case 2:
                    if (m_robot.m_components[2] != "None")
                    {
                        l.Add("None");
                    }
                    foreach (string s in m_sensorComponentsNames)
                    {
                        if (m_robot.m_components[1] != s && m_robot.m_components[2] != s)
                        {
                            l.Add(s);
                        }
                    }
                    m_sensor2DropDown.choices = l;
                    break;
                case 3:
                    if (m_robot.m_components[3] != "None")
                    {
                        l.Add("None");
                    }
                    foreach (string s in m_toolComponentsNames)
                    {
                        if (m_robot.m_components[3] != s && m_robot.m_components[4] != s && m_robot.m_components[5] != s)
                        {
                            l.Add(s);
                        }
                    }
                    m_tool1DropDown.choices = l;
                    break;
                case 4:
                    if (m_robot.m_components[4] != "None")
                    {
                        l.Add("None");
                    }
                    foreach (string s in m_toolComponentsNames)
                    {
                        if (m_robot.m_components[3] != s && m_robot.m_components[4] != s && m_robot.m_components[5] != s)
                        {
                            l.Add(s);
                        }
                    }
                    m_tool2DropDown.choices = l;
                    break;
                case 5:
                    if (m_robot.m_components[5] != "None")
                    {
                        l.Add("None");
                    }
                    foreach (string s in m_toolComponentsNames)
                    {
                        if (m_robot.m_components[3] != s && m_robot.m_components[4] != s && m_robot.m_components[5] != s)
                        {
                            l.Add(s);
                        }
                    }
                    m_tool3DropDown.choices = l;
                    break;
            }
        }
    }
    private void UpdateRobotComponents(int index, string newvalue)
    {
        m_robot.m_components[index] = newvalue;
        Transform robotComponentTransform = m_robot.transform.GetChild(0);

        for(int i = robotComponentTransform.childCount -1; i >= 0; i--)
        {
            Destroy(robotComponentTransform.GetChild(i).gameObject);
        }
        foreach(string comp in m_robot.m_components)
        {
            GameObject c;
            if (m_stringComponentDic.TryGetValue(comp,out c))
            {
                Instantiate(c, robotComponentTransform);
            }
        }
        UpdateComponentDropDown(-1);
    }
}
