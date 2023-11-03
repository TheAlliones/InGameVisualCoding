using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldLoader : MonoBehaviour
{
    public static WorldLoader Instance;
    public Tilemap m_forground;
    public Tilemap m_background;
    public Tile[] m_tiles;
    public string m_levelName;
    public string m_levelStartText;
    public string m_levelEndText;

    public GameObject m_robotPrefab;
    public GameObject m_levelRobotPrefab;

    private int m_width;
    private int m_height;
    private Dictionary<string, int> m_tilesIds;
    void Start()
    {
        Instance = this;
        m_tilesIds = new Dictionary<string, int>();
        int i = 0;
        foreach (Tile t in m_tiles)
        {
            m_tilesIds.Add(t.name, i);
            i++;
        }
    }

    public void LoadLevel(int index, string levelName, bool resourceLevel, bool firstLoad)
    {
        WorldManager manager = GameObject.Find("WorldManager").GetComponent<WorldManager>();
        manager.m_levelIndex = index;
        manager.m_levelName = levelName;
        manager.m_levelResourceLevel = resourceLevel;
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
        if (firstLoad) {
            m_width = save.m_width;
            m_height = save.m_height;
            Robot levelRobot = GameObject.Find("LevelRobot").GetComponent<Robot>();
            levelRobot.m_savedProgramm = save.m_levelRobot;
            levelRobot.m_name = save.m_name;
            levelRobot.m_components = new string[] { "Level" };
            levelRobot.setProgramm(Converter.ConvertProgrammOnSave(JsonUtility.FromJson<SaveProgramm>(save.m_levelRobot)));
            StartCoroutine("CenterCamera");
        }
        m_levelName = save.m_name;
        m_levelStartText = save.m_startText;
        m_levelEndText = save.m_endText;
    }

    private IEnumerator CenterCamera()
    {
        yield return new WaitForFixedUpdate();
        Camera.main.transform.position = new Vector3(m_width / 2, m_height / 2, Camera.main.transform.position.z);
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

        Dictionary<Vector3Int, string> propertiesDic = new Dictionary<Vector3Int, string>();
        int ja = 0;
        foreach (string value in save.m_robotTags)
        {
            Vector3Int pos = new Vector3Int(save.m_tagPositions[ja], save.m_tagPositions[ja + 1]);
            ja += 2;
            propertiesDic.Add(pos, value);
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
                Robot robotComp = robot.GetComponent<Robot>();
                robotComp.m_direction = save.m_background[i] - 3;
                robotComp.setStartPos(new Vector3Int(x,y, save.m_background[i] - 3));
                string tag;
                if(propertiesDic.TryGetValue(new Vector3Int(x, y, 0), out tag))
                {
                    robotComp.m_tag = tag;
                }
            }
        }
    }

    private void SetTile(int x, int y, Tile tile, Tilemap map)
    {
        map.SetTile(new Vector3Int(x, y, 0), tile);

    }
    public void SetTile(int x, int y, int tileId, bool forground)
    {
        if (forground)
        {
            m_forground.SetTile(new Vector3Int(x, y, 0), m_tiles[tileId]);
        }
        else
        {
            m_background.SetTile(new Vector3Int(x, y, 0), m_tiles[tileId]);
        }
    }
    public int GetTileId(int x, int y, bool forground)
    {
        TileBase t = null;
        if (forground)
        {
            t = m_forground.GetTile(new Vector3Int(x, y, 0));
        }
        else
        {
            t = m_background.GetTile(new Vector3Int(x, y, 0));
        }
        if(t == null)
        {
            return -1;
        }
        int id;
        if (m_tilesIds.TryGetValue(t.name, out id))
        {
            return id;
        }
        return -1;
    }
}
