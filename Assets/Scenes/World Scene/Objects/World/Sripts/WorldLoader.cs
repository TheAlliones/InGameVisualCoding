using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldLoader : MonoBehaviour
{
    public Tilemap m_forground;
    public Tilemap m_background;
    public Tile[] m_tiles;

    public GameObject m_robotPrefab;
    void Start()
    {
    }

    public void LoadLevel(int index, string levelName, bool resourceLevel)
    {
        GameObject.Find("WorldManager").GetComponent<WorldManager>().m_levelIndex = index;
        GameObject.Find("WorldManager").GetComponent<WorldManager>().m_levelName = levelName;
        GameObject.Find("WorldManager").GetComponent<WorldManager>().m_levelResourceLevel = resourceLevel;
        m_forground.ClearAllTiles();
        m_background.ClearAllTiles();
        LevelSave save;
        if (resourceLevel)
        {
            TextAsset[] files = Resources.LoadAll<TextAsset>("Levels");
            save = JsonUtility.FromJson<LevelSave>(files[index].text);
        }
        else
        {
            string m_saveString = "";
            string path = Path.Combine(Application.persistentDataPath + "/Levels/" + levelName + ".dat");
            if (File.Exists(path))
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    string data = reader.ReadToEnd();
                    m_saveString = data;
                }
            }
            if (m_saveString == "") return;
            save = JsonUtility.FromJson<LevelSave>(m_saveString);
        }
        for (int i = 0; i < save.m_width * save.m_height; i++)
        {
            int y = i / save.m_width;
            int x = i % save.m_width;
            SetTile(x, y, m_tiles[save.m_background[i]], m_background);
            if (save.m_forground[i] != -1)
            {
                SetTile(x, y, m_tiles[save.m_forground[i]], m_forground);
            }
        }
    }

    public void LoadRobot(int index, string levelName, bool resourceLevel)
    {
        LevelSave save;
        if (resourceLevel)
        {
            TextAsset[] files = Resources.LoadAll<TextAsset>("Levels");
            save = JsonUtility.FromJson<LevelSave>(files[index].text);
        }
        else
        {
            string m_saveString = "";
            string path = Path.Combine(Application.persistentDataPath + "/Levels/" + levelName + ".dat");
            if (File.Exists(path))
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    string data = reader.ReadToEnd();
                    m_saveString = data;
                }
            }
            if (m_saveString == "") return;
            save = JsonUtility.FromJson<LevelSave>(m_saveString);
        }
        for (int i = 0; i < save.m_width * save.m_height; i++)
        {
            int y = i / save.m_width;
            int x = i % save.m_width; 
            if (save.m_background[i] > 2 && save.m_background[i] < 7)
            {
                GameObject robot = Instantiate(m_robotPrefab);
                GameObject robots = GameObject.Find("Robots");
                robot.transform.position = new Vector3(x, y, 0);
                robot.transform.parent = robots.transform;
                robot.transform.Rotate(new Vector3(0, 0, 90 * (save.m_background[i] - 3) * -1));
                robot.GetComponent<Robot>().m_direction = save.m_background[i] - 3;
                robot.GetComponent<Robot>().setStartPos(new Vector3Int(x,y, save.m_background[i] - 3));
            }
        }
    }

    private void SetTile(int x, int y, Tile tile, Tilemap map)
    {
        map.SetTile(new Vector3Int(x, y, 0), tile);

    }
}
