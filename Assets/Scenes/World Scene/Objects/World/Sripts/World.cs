using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class World : MonoBehaviour
{
    public Tilemap m_background;
    public Tilemap m_forground;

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
}
