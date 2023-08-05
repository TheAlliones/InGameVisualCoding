using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_RobotPosition : Expression
    {

        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[2];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            string tag = Text.fromData(mc_getData_data).getValue();
            Robot[] r = RobotManager.Instance.FindRobotByTag(tag);
            if(r.Length > 0)
            {
                Transform tr = r[0].transform;
                m_evaluatedData[0] = new Number(tr.position.x);
                m_evaluatedData[1] = new Number(tr.position.y);
            }
            else
            {
                m_evaluatedData[0] = new Number(-1);
                m_evaluatedData[1] = new Number(-1);
            }
        }
    }
}