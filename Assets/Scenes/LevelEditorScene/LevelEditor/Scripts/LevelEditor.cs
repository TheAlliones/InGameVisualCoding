using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelEditor : MonoBehaviour
{
    public Tilemap m_forground;
    public Tilemap m_background;
    public Camera m_camera;
    public Tile[] m_tiles;
    public Dictionary<string, int> m_tilesPositions;
    public string m_name = "";
    public int m_width = 0;
    public int m_height = 0;





    private void Start()
    {
        m_tilesPositions = new Dictionary<string, int>();
        for(int i = 0; i < m_tiles.Length; i++)
        {
            m_tilesPositions.Add(m_tiles[i].name, i);
        }
        CreateNewLevel("Level",25,25);
    }
  

    public void CreateNewLevel(string name, int width, int height)
    {
        m_name = name;
        m_width = width;
        m_height = height;
        m_forground.ClearAllTiles();
        m_background.ClearAllTiles();
        m_camera.transform.position = new Vector3(m_width / 2, m_height / 2, m_camera.transform.position.z);
        for(int ix = 0; ix < m_width; ix++)
        {
            for (int iy = 0; iy < m_height; iy++)
            {
                setTileInBackground(ix, iy, "BaseTile");
            }
        }
    }


    public void SetTile(int x, int y, Tile tile, Tilemap map)
    {
        if (x < 0 || x >= m_width)
        {
            return;
        }
        if (y < 0 || y >= m_height)
        {
            return;
        }
        map.SetTile(new Vector3Int(x, y, 0), tile);
    }

    public void setTileInForground(int x, int y, string tile)
    {
        if(tile == "None")
        {
            SetTile(x, y, null, m_forground);
        }
        else
        {
            SetTile(x, y, m_tiles[m_tilesPositions[tile]], m_forground);
        }

    }
    public void setTileInBackground(int x, int y, string tile)
    {
        SetTile(x, y, m_tiles[m_tilesPositions[tile]], m_background);
    }
}
