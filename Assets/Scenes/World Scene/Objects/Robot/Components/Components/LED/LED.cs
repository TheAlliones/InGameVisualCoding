using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VisualScripting;

public class LED : RobotComponent
{
    //SerializeFields
    [SerializeField] Sprite textureOff;
    [SerializeField] Sprite textureOn;
    //Public
    //Private
    private SpriteRenderer render;
    private bool off;
    //Protected

    public LED() : base("LED")
    {
        
    }

    private void Awake()
    {
        render = GetComponent<SpriteRenderer>();
        off = false;
        render.sprite = textureOff;
    }

    public override Data[] executeMethod(string method, Data[] data)
    {
        switch (method)
        {
            case "Toggle":
                off = !off;
                if (off)
                {
                    render.sprite = textureOn;
                }
                else
                {
                    render.sprite = textureOff;
                }
                break;
            case "SetState":
                if (Boolean.fromData(data[0]).getValue())
                {
                    render.sprite = textureOn;
                }
                else
                {
                    render.sprite = textureOff;
                }
                break;
        }
        return null;
    }
}
