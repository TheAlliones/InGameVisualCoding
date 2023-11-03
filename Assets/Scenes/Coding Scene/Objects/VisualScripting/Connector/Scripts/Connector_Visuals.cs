using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Connector_Visuals : MonoBehaviour
{
    private Camera m_camera;
    private Transform m_start;
    private Transform m_end;
    private LineRenderer m_renderer;
    private Connector_Handle m_connector;

    public Sprite[] m_type_sprites;
    public Color[] m_type_colors;


    private void Start()
    {
        m_camera = Camera.main;
        m_start = transform.parent.GetChild(0);
        m_end = transform.parent.GetChild(1);
        m_renderer = GetComponent<LineRenderer>();
        m_renderer.positionCount = 2;
        m_connector = transform.parent.GetComponent<Connector_Handle>();

        m_renderer.startColor = m_type_colors[(int)m_connector.m_type];
        m_renderer.endColor = m_type_colors[(int)m_connector.m_type];
        m_start.GetComponent<SpriteRenderer>().sprite = m_type_sprites[(int)m_connector.m_type];
        m_end.GetComponent<SpriteRenderer>().sprite = m_type_sprites[(int)m_connector.m_type];
    }

    private void Update()
    {
        Vector3 mP = GetMousePos();
        mP.z = 5000;
        m_start.position = m_connector.m_StartNode ? m_connector.m_StartNode.transform.position : mP;
        m_end.position = m_connector.m_EndNode ? m_connector.m_EndNode.transform.position : mP;
        UpdateLine();
    }



    public void UpdateType()
    {
        m_renderer.startColor = m_type_colors[(int)m_connector.m_type];
        m_renderer.endColor = m_type_colors[(int)m_connector.m_type];
        m_start.GetComponent<SpriteRenderer>().sprite = m_type_sprites[(int)m_connector.m_type];
        m_end.GetComponent<SpriteRenderer>().sprite = m_type_sprites[(int)m_connector.m_type];
    }
    public void UpdateLine() 
    {
        m_renderer.SetPosition(0, m_start.position);
        m_renderer.SetPosition(1, m_end.position);
    }

    Vector3 GetMousePos()
    {
        var mousePos = m_camera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        mousePos.z = 1;
        return mousePos;
    }
}
