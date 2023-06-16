using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VisualScripting;

public class Marker : RobotComponent
{
    public Tile m_markTile;
    public Marker() : base("Marker")
    {

    }


    public override Data[] executeMethod(string method, Data[] data)
    {
        switch (method)
        {
            case "Mark":
                Utils.world.m_markedTiles.SetTile(Vector3Int.RoundToInt(m_robot.transform.position), m_markTile);
                break;
        }
        return null;
    }
}