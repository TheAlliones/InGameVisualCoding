using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Camera_Movment : MonoBehaviour
{
    private Vector3 m_Origin;
    private Vector3 m_Diference;
    private bool m_Drag = false;

    private void LateUpdate()
    {
        if (m_Drag == true)
        {
            Camera.main.transform.position = m_Origin - m_Diference;
        }
    }

    private void OnMouseDrag()
    {
        if (!Utils.movable) return;
        if (Utils.overUI)
        {
            return;
        }
        onDown();
    }

    private void OnMouseDown()
    {
        if (!Utils.movable) return;
        onDown();
    }

    private void OnMouseUp()
    {
        m_Drag = false;
    }


    private void onDown()
    {
        m_Diference = (Camera.main.ScreenToWorldPoint(Input.mousePosition)) - Camera.main.transform.position;
        if (m_Drag == false)
        {
            m_Drag = true;
            m_Origin = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
    }

}
