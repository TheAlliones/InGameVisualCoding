using UnityEngine.Tilemaps;
[System.Serializable]
public class LevelSave
{
    public string m_name;
    public int m_width;
    public int m_height;
    public int[] m_forground;
    public int[] m_background;
    public string m_levelRobot;
    public string[] m_robotTags;
    public int[] m_tagPositions;
    public string m_startText;
    public string m_endText;
}

