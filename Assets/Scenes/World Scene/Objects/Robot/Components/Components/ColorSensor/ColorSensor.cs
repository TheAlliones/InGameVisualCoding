using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;
using Boolean = VisualScripting.Boolean;

public class ColorSensor : RobotComponent
{
    private Dictionary<string, string> colors;


    public ColorSensor() : base("ColorSensor")
    {
        colors = new Dictionary<string, string>();
        colors.Add("EndTile", "Red");
        colors.Add("StartTile", "Green");
        colors.Add("StartTile_East", "Green");
        colors.Add("StartTile_West", "Green");
        colors.Add("StartTile_South", "Green");
        colors.Add("StartTile_North", "Green");
    }

    public override Data[] executeMethod(string method, Data[] data)
    {
        string color = "Gray";
        if (Utils.world.m_markedTiles.GetTile(Vector3Int.RoundToInt(m_robot.transform.position)) != null)
        {
            color = "Yellow";
        }
        else
        {
            string tileName = Utils.world.GetTileInBackground(Vector3Int.RoundToInt(m_robot.transform.position)).name;
            if (colors.ContainsKey(tileName))
            {
                color = colors[tileName];
            }

        }
        if(method == "GetColor")
        {
            return new Data[] { new Text(color) };
        }
        else
        {
            return new Data[] { new Boolean(color == "Yellow") };
        }

    }
}
