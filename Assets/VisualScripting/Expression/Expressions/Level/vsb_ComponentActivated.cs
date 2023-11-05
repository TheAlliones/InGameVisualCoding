using UnityEngine;
using System.Collections;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VisualScripting
{
    public class vsb_ComponentActivated : Expression
    {
        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            string tag = Text.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(GetData(1));
            string text = Text.fromData(mc_getData_data).getValue();
            
            Robot[] r = RobotManager.Instance.FindRobotByTag(tag);
            if (r.Length > 0)
            {
                ComponentManager cmanager = r[0].m_cmanager;
                m_evaluatedData[0] = new Number(cmanager.getComponentActivated(text));
            }
            else
            {
                m_evaluatedData[0] = new Number(0);
            }
        }
    }
}
