using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Handle_DragDrop : MonoBehaviour
{
    private GameObject m_baseBlock;
    private Code m_code;
    private Vector3 m_dragOffset;
    private Camera m_cam;
    private float m_speed = 400;
    private bool m_dragged = false;
    private void Start()
    {
        m_baseBlock = transform.parent.gameObject;
        m_cam = Camera.main;
        m_code = m_baseBlock.transform.parent.GetComponent<Code>();
    }

    private void OnMouseDown()
    {
        if (Utils.overUI)
        {
            return;
        }
        m_dragOffset = m_baseBlock.transform.position - GetMousePos();
        m_dragged = true;
    }

    private void OnMouseDrag()
    {
        if (m_dragged)
        {
            m_baseBlock.transform.position = Vector3.MoveTowards(transform.position, GetMousePos() + m_dragOffset, m_speed * Time.deltaTime);
        }
        
    }

    private void OnMouseUp()
    {
        if (m_code.getOnTrashCan())
        {
            m_code.removeBlock(m_baseBlock);
        }
        m_dragged = false;
    }

    Vector3 GetMousePos()
    {
        var mousePos = m_cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        return mousePos;
    }

}
