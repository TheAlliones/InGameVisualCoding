using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BlockSortingOrder : MonoBehaviour
{
    public Renderer[] renderers;
    public Canvas[] canvases;



    public int setSortingOrder(int value)
    {
        int v = value;
        foreach(Renderer r in renderers)
        {
            r.sortingOrder = v;
            v++;
        }
        foreach (Canvas c in canvases)
        {
            c.sortingOrder = v;
            v++;
        }
        return v-value;
    }
}
