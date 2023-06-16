using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    private TextField m_nameTextField;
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
    public Color[] m_statesColors;
    public ProgrammState m_state;

    private void Start()
    {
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
        m_nameTextField = m_interface.Q<TextField>("NameTextField");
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
            m_nameTextField.SetValueWithoutNotify(m_robot.m_name);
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
            Utils.console.Log("System", "Can't Load Robot is Active!");
            return;
        }
        string filePath = Application.persistentDataPath + "/Robots/" + m_loadDropDown.value + ".dat";
        string saveString;
        using (StreamReader reader = new StreamReader(filePath))
        {
            string data = reader.ReadToEnd();
            saveString = data;
        }
        if (saveString == "") return;
        RobotSave save = JsonUtility.FromJson<RobotSave>(saveString);
        m_robot.ResetRobot();
        m_nameTextField.value = save.m_name;
        m_robot.m_name = save.m_name;
        m_robot.m_savedProgramm = save.m_saveProgramm;
        m_robot.setProgramm(Compiler.CompileProgrammOnSave(JsonUtility.FromJson<SaveProgramm>(save.m_saveProgramm)));
        m_robot.ResetRobot();
        m_loadPopUp.style.display = DisplayStyle.None;
    }
}
