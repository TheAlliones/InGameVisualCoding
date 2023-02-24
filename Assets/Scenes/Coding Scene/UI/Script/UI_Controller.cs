using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UI_Controller : MonoBehaviour
{
    private Camera cam;
    public Code m_code;

    private UIDocument m_document;
    private VisualElement m_root;

    private Button m_Back_Button;
    private Button m_ZoomPlus_Button;
    private Button m_ZoomMinus_Button;
    private VisualElement m_TrashCan;

    private void Start()
    {
        cam = Camera.main;
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_Back_Button = m_root.Q<Button>("Back_Button");
        m_ZoomPlus_Button = m_root.Q<Button>("ZoomPlus_Button");
        m_ZoomMinus_Button = m_root.Q<Button>("ZoomMinus_Button");
        m_TrashCan = m_root.Q("TrashCan");



        m_Back_Button.RegisterCallback<ClickEvent>(evt => m_code.Back());
        m_TrashCan.RegisterCallback<MouseEnterEvent>(evt => m_code.setOnTrashCan(true));
        m_TrashCan.RegisterCallback<MouseLeaveEvent>(evt => m_code.setOnTrashCan(false));
        m_ZoomPlus_Button.RegisterCallback<ClickEvent>(evt => CamZoom(-0.5f));
        m_ZoomMinus_Button.RegisterCallback<ClickEvent>(evt => CamZoom(0.5f));
    }



    private void CamZoom(float direction)
    {
        cam.orthographicSize += direction;
        if(cam.orthographicSize < 1)
        {
            cam.orthographicSize = 1;
        }else if(cam.orthographicSize > 15)
        {
            cam.orthographicSize = 15;
        }
        cam.transform.GetChild(1).GetComponent<Camera_Collider>().UpdateCollider();
    }
}
