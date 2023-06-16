using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class World : MonoBehaviour
{
    public Tilemap m_background;
    public Tilemap m_forground;
    public Tilemap m_markedTiles;

    void Start()
    {
        Utils.world = this;
    }

    public bool isFreeInForground(int x, int y)
    {
        Vector3Int tilePosition = new Vector3Int(x, y, 0);
        TileBase tile = m_forground.GetTile(tilePosition); 
        return tile == null;
    }

    public bool onTarget(Robot r)
    {
        Vector3Int tilePosition = new Vector3Int((int)r.transform.position.x, (int)r.transform.position.y, 0);
        TileBase tile = m_background.GetTile(tilePosition);
        return tile.name == "EndTile";
    }

    public void Reset()
    {
        m_markedTiles.ClearAllTiles();
    }
}
