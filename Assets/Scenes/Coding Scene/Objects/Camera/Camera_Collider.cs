
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Collider : MonoBehaviour
{
    private Camera m_cam;
    private BoxCollider2D m_camBox;
    private float m_sizeX, m_sizeY, m_ratio;

    private void Start()
    {
        m_cam = Camera.main;
        m_camBox = GetComponent<BoxCollider2D>();
        UpdateCollider();
    }

    private void UpdateCollider()
    {
        m_sizeY = m_cam.orthographicSize * 2;
        m_ratio = (float)Screen.width / (float)Screen.height;
        m_sizeX = m_sizeY * m_ratio;
        m_camBox.size = new Vector2(m_sizeX, m_sizeY);
    }
}
