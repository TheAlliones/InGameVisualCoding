using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelSaveLoadSystem : MonoBehaviour
{
    public void Start()
    {
        if (!Directory.Exists(Application.persistentDataPath + "/Levels"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/Levels");
        }
    }

    public LevelEditor m_editor;
    public void Save()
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
        string savestring =  JsonUtility.ToJson(save);
        string filePath = Application.persistentDataPath + "/Levels/" + save.m_name + ".dat";
        File.WriteAllText(filePath, savestring);
    }

    public void Load(string name)
    {
        string m_saveString = "";
        string path = Path.Combine(Application.persistentDataPath + "/Levels/" + name + ".dat");
        if (File.Exists(path))
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string data = reader.ReadToEnd();
                m_saveString =  data;
            }
        }
        if (m_saveString == "") return;
        LevelSave save = JsonUtility.FromJson<LevelSave>(m_saveString);
        m_editor.CreateNewLevel(save.m_name, save.m_width, save.m_height);
        for (int i = 0; i < save.m_width * save.m_height; i++)
        {
            int y = i / save.m_width;
            int x = i % save.m_width;
            m_editor.SetTile(x, y, m_editor.m_tiles[save.m_background[i]], m_editor.m_background);
            if(save.m_forground[i] != -1)
            {
                m_editor.SetTile(x, y, m_editor.m_tiles[save.m_forground[i]], m_editor.m_forground);
            }
        }
    }
}
