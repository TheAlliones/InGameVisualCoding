using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class RobotEditor : MonoBehaviour
{
    private bool m_selected = false;
    private LevelEditor m_editor;
    private GameObject m_marker;
    public Tilemap m_background;
    public int m_activePosition;
    public List<Vector3Int> m_positions;
    private TextFieldAutoFit m_robotPropertiesTagField;
    public Dictionary<Vector3Int, string> m_propertiesDic;

    public void Start()
    {
        m_editor = GetComponent<LevelEditor>();
        m_marker = GameObject.Find("RobotSelectorMarker");
        m_marker.GetComponent<SpriteRenderer>().enabled = false; 
        if(m_background == null)
        {
            m_background = GameObject.Find("Background").GetComponent<Tilemap>();
        }
        if(m_propertiesDic == null)
        {
            m_propertiesDic = new Dictionary<Vector3Int, string>();
        }
    }
    public void LoadFromArrays(string[] tags, int[] posi)
    {
        int i = 0;
        foreach(string value in tags)
        {
            Vector3Int pos = new Vector3Int(posi[i], posi[i + 1]);
            i += 2;
            m_propertiesDic.Add(pos, value);
        }
    }
    public string[] GetTags(out int[] positions)
    {
        List<string> tags = new List<string>();
        List<int> poss = new List<int>();
        foreach (KeyValuePair<Vector3Int, string> kvp in m_propertiesDic)
        {
            Vector3Int key = kvp.Key;
            string value = kvp.Value;
            if (IsTileRobotSpawner(key))
            {
                tags.Add(value);
                poss.Add(key.x);
                poss.Add(key.y);
            }
        }
        positions = poss.ToArray();
        return tags.ToArray();
    }
    public void ResetEditor()
    {
        m_propertiesDic = new Dictionary<Vector3Int, string>();
    }
    public void SetTagField(TextFieldAutoFit field)
    {
        m_robotPropertiesTagField = field;
        m_robotPropertiesTagField.RegisterValueChangedCallback(changeTag);
    }
    public bool SelectedTool()
    {
        m_selected = !m_selected;
        if (m_selected)
        {
            Selected();
        }
        else
        {
            UnSelected();
        }
        return m_selected;
    }
    public void Selected()
    {
        m_selected = true;
        m_marker.GetComponent<SpriteRenderer>().enabled = true;
        FindAllTiles();
        UpdateMarkerPosition();
        if (m_activePosition == -1) return;
        if (m_propertiesDic.TryGetValue(m_positions[m_activePosition], out string value))
        {
            m_robotPropertiesTagField.SetText(value);
        }
        else
        {
            m_robotPropertiesTagField.SetText("");
        }
    }
    public void UnSelected()
    {
        m_selected = false;
        if(m_marker == null)
        {
            m_marker = GameObject.Find("RobotSelectorMarker");
        }
        m_marker.GetComponent<SpriteRenderer>().enabled = false;
    }
    public void Next()
    {
        if (m_activePosition == -1) return;
        m_activePosition--;
        if (m_activePosition < 0)
        {
            m_activePosition = m_positions.Count-1;
        }
        if(m_propertiesDic.TryGetValue(m_positions[m_activePosition], out string value)){
            m_robotPropertiesTagField.SetText(value);
        }
        else
        {
            m_robotPropertiesTagField.SetText("");
        }
        UpdateMarkerPosition();
    }
    public void Previous()
    {
        if (m_activePosition == -1) return;
        m_activePosition++;
        if (m_activePosition >= m_positions.Count)
        {
            m_activePosition = 0;
        }
        if (m_propertiesDic.TryGetValue(m_positions[m_activePosition], out string value))
        {
            m_robotPropertiesTagField.SetText(value);
        }
        else
        {
            m_robotPropertiesTagField.SetText("");
        }
        UpdateMarkerPosition();
    }
    private void FindAllTiles()
    {
        m_positions = new List<Vector3Int>();
        Vector3Int pos  = Vector3Int.zero;
        for(int x = 0; x < m_editor.m_width; x++)
        {
            for (int y = 0; y < m_editor.m_height; y++)
            {
                pos.x = x;
                pos.y = y;
                if (IsTileRobotSpawner(pos))
                {
                    m_positions.Add(pos);
                }
            }
        }
        m_activePosition = -1;
        if (m_positions.Count > 0)
        {
            m_activePosition = 0;
        }
    }
    private bool IsTileRobotSpawner(Vector3Int position)
    {
        return m_background.GetTile(position).name.Contains("StartTile");
    }
    private void UpdateMarkerPosition()
    {
        if(m_activePosition == -1)
        {
            m_marker.GetComponent<SpriteRenderer>().enabled = false;
            return;
        }
        Vector3Int pos = m_positions[m_activePosition];
        m_marker.transform.position = new Vector3(pos.x, pos.y, 0);
    }
    private void changeTag(ChangeEvent<string> evt)
    {
        if(m_activePosition < 0 || m_activePosition > m_positions.Count -1) m_activePosition = 0;
        if (m_positions.Count == 0) return;
        m_propertiesDic[m_positions[m_activePosition]] = evt.newValue;
    }

}
