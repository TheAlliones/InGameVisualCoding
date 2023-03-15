using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIController : MonoBehaviour
{

    private UIDocument m_document;
    private VisualElement m_root;
    private Slider m_sptslider;
    void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;
        m_sptslider = m_root.Q<Slider>("SecondsPerTickSlider");
        m_sptslider.RegisterCallback<ChangeEvent<float>>(OnSliderChange);
        m_sptslider.value = ProgrammExecuter.getSecPerTick();
    }

    private void OnSliderChange(ChangeEvent<float> evt)
    {
        ProgrammExecuter.setSecPerTick(evt.newValue);
    }

}
