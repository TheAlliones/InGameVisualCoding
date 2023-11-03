using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_Print : Expression
    {

        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            string name = m_programm.m_programmExecuter.m_robot.m_name;
            if (mc_getData_data == null)
            {
               Utils.console.Log(name, "");
            }
            else
            {
                Utils.console.Log(name, mc_getData_data.toString());
            }
        }
    }
}