using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDrag : MonoBehaviour
{
    private PlayerInput m_playerInput;
    private InputAction m_wMousePositionAction;
    private InputAction m_wMousePressAction;

    private InputAction m_aTouchPosition0Action;
    private InputAction m_aTouchContact0Action;
    private InputAction m_aTouchPosition1Action;
    private InputAction m_aTouchContact1Action;
    private Vector3 m_origin;
    private Vector3 m_difference;

    public bool m_isDrag;

    private void Awake()
    {
        m_playerInput = GetComponent<PlayerInput>();
        m_wMousePressAction = m_playerInput.actions.FindAction("WCameraDragPressed");
        m_wMousePositionAction = m_playerInput.actions.FindAction("WCameraDragPosition");
        m_aTouchPosition0Action = m_playerInput.actions.FindAction("ACameraDragPosition0");
        m_aTouchContact0Action = m_playerInput.actions.FindAction("ACameraDragContact0");
        m_aTouchPosition1Action = m_playerInput.actions.FindAction("ACameraDragPosition1");
        m_aTouchContact1Action = m_playerInput.actions.FindAction("ACameraDragContact1");
    }


    private void LateUpdate()
    {
        
        if (m_aTouchContact0Action.IsPressed() && m_aTouchContact1Action.IsPressed())
        {
            if (!m_isDrag) m_origin = GetTouchPosition();
            m_isDrag = true;
            m_difference = GetTouchPosition() - transform.position;
            transform.position = m_origin - m_difference;
        }else if (m_wMousePressAction.ReadValue<float>() == 1)
        {
            if(!m_isDrag) m_origin = GetMousePosition();
            m_isDrag = true;
            m_difference = GetMousePosition() - transform.position;
            transform.position = m_origin - m_difference;
        }
        else
        {
            m_isDrag = false;
        }
        Camera.main.orthographicSize = Mathf.Min(20,Mathf.Max(2,Camera.main.orthographicSize - Input.mouseScrollDelta.y * Mathf.Min(0.3f,0.3f * Camera.main.orthographicSize/5)));
    }

    private Vector3 GetMousePosition()
    {
        return Camera.main.ScreenToWorldPoint(m_wMousePositionAction.ReadValue<Vector2>());
    }

    private Vector3 GetTouchPosition() {
        Vector2 pos = (m_aTouchPosition0Action.ReadValue<Vector2>() + m_aTouchPosition1Action.ReadValue<Vector2>()) / 2;
        return Camera.main.ScreenToWorldPoint(pos);
    }
}
