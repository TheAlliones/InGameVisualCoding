using SFB;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Tilemaps;
using System.Text;

public class LevelSaveLoadSystem : MonoBehaviour
{
    private string m_saveString;

    public void Start()
    {
        if (!Directory.Exists(Application.persistentDataPath + "/Levels"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/Levels");
        }
    }

    public LevelEditor m_editor;
    public RobotEditor m_robotEditor;
    public void Save()
    {
        if (m_editor.m_name == "") return;
        string saveString = GetSaveString();
        string filePath = Application.persistentDataPath + "/Levels/" + m_editor.m_name + ".dat";
        File.WriteAllText(filePath, saveString);
    }
    public void Load(string name)
    {
        string saveString = "";
        string path = Path.Combine(Application.persistentDataPath + "/Levels/" + name + ".dat");
        if (File.Exists(path))
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string data = reader.ReadToEnd();
                saveString =  data;
            }
        }
        m_saveString = saveString;
        StartCoroutine("LoadLevelFromString");
    }



#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void DownloadFile(string gameObjectName, string methodName, string filename, byte[] byteArray, int byteArraySize);


    public void OnFileDownload() {
        Debug.Log("File Successfully Downloaded");
    }

    [DllImport("__Internal")]
    private static extern void UploadFile(string gameObjectName, string methodName, string filter, bool multiple);
    
    public void OnFileUpload(string url) {
        StartCoroutine(OutputRoutineOpen(url));
    }
#endif

    public void Export()
    {
        if (m_editor.m_name == "") return;
        string saveString = GetSaveString();
#if UNITY_WEBGL && !UNITY_EDITOR
        var bytes = Encoding.UTF8.GetBytes(saveString);
        DownloadFile(gameObject.name, "OnFileDownload", m_editor.m_name + ".dat", bytes, bytes.Length);
#else
        string path = SFB.StandaloneFileBrowser.SaveFilePanel("Save File", "", m_editor.m_name, "dat");
        if (!string.IsNullOrEmpty(path))
        {
            File.WriteAllText(path, saveString);
        }
#endif
    }

    public void Import()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
    UploadFile(gameObject.name, "OnFileUpload", ".dat", false);
#else
            string[] paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", "dat", false);
            if (paths.Length > 0)
            {
                StartCoroutine(OutputRoutineOpen(new System.Uri(paths[0]).AbsoluteUri));
            }
#endif
    }

    private string GetSaveString()
    {
        LevelSave save = new LevelSave();
        save.m_name = m_editor.m_name;
        save.m_width = m_editor.m_width;
        save.m_height = m_editor.m_height;
        save.m_forground = new int[save.m_width * save.m_height];
        save.m_background = new int[save.m_width * save.m_height];
        for (int i = 0; i < save.m_width * save.m_height; i++)
        {
            int y = i / save.m_width;
            int x = i % save.m_width;
            TileBase t = m_editor.m_forground.GetTile(new Vector3Int(x, y, 0));
            if (t == null)
            {
                save.m_forground[i] = -1;
            }
            else
            {
                string name = t.name;
                int index = m_editor.m_tilesPositions[name];
                save.m_forground[i] = index;
            }
            t = m_editor.m_background.GetTile(new Vector3Int(x, y, 0));
            if (t == null)
            {
                Debug.Log("Fail");
                save.m_background[i] = 0;
            }
            else
            {
                string name = t.name;
                int index = m_editor.m_tilesPositions[name];
                save.m_background[i] = index;
            }
        }
        Robot robot = GameObject.Find("Robots").transform.GetChild(0).GetComponent<Robot>();
        save.m_levelRobot = robot.m_savedProgramm;
        int[] tagPositions;
        save.m_robotTags = m_robotEditor.GetTags(out tagPositions);
        save.m_tagPositions = tagPositions;
        save.m_startText = m_editor.m_startText;
        save.m_endText = m_editor.m_endText;
        return JsonUtility.ToJson(save);
    }

    private IEnumerator LoadLevelFromString()
    {
        if (m_saveString != "")
        {
            LevelSave save = JsonUtility.FromJson<LevelSave>(m_saveString);
            m_editor.CreateNewLevel(save.m_name, save.m_width, save.m_height);
            for (int i = 0; i < save.m_width * save.m_height; i++)
            {
                int y = i / save.m_width;
                int x = i % save.m_width;
                m_editor.SetTile(x, y, m_editor.m_tiles[save.m_background[i]], m_editor.m_background);
                if (save.m_forground[i] != -1)
                {
                    m_editor.SetTile(x, y, m_editor.m_tiles[save.m_forground[i]], m_editor.m_forground);
                }
            }
            yield return new WaitForFixedUpdate();
            Robot levelRobot = GameObject.Find("Robots").transform.GetChild(0).GetComponent<Robot>();
            levelRobot.m_savedProgramm = save.m_levelRobot;
            levelRobot.m_name = save.m_name;
            levelRobot.m_components = new string[] { "Level" };
            levelRobot.setProgramm(Converter.ConvertProgrammOnSave(JsonUtility.FromJson<SaveProgramm>(save.m_levelRobot)));
            m_robotEditor.LoadFromArrays(save.m_robotTags, save.m_tagPositions);
            m_editor.m_startText = save.m_startText;
            m_editor.m_endText = save.m_endText;
            EditorToolsInterfaceController.instance.setLevelTexts(save.m_startText, save.m_endText);
        }
    }
    private IEnumerator OutputRoutineOpen(string url)
    {
        UnityWebRequest www = UnityWebRequest.Get(url);
        yield return www.SendWebRequest();
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("WWW ERROR: " + www.error);
        }
        else
        {
            m_saveString = www.downloadHandler.text;
            StartCoroutine("LoadLevelFromString");
        }
    }
}
