using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_RobotOnTarget : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            string tag = Text.fromData(mc_getData_data).getValue();
            Robot[] rs = RobotManager.Instance.FindRobotByTag(tag);
            bool onTarget = true;
            if (rs.Length > 0)
            {
                foreach(Robot r in rs)
                {
                    if (!Utils.world.onTarget(r))
                    {
                        onTarget = false;
                        break;
                    }
                }
                m_evaluatedData[0] = new Boolean(onTarget);
            }
            else
            {
                m_evaluatedData[0] = new Boolean(false);
            }
        }
    }
}