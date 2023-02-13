using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_DataBranch : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[3];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            m_evaluatedData[0] = mc_getData_data;
            m_evaluatedData[1] = mc_getData_data;
            m_evaluatedData[2] = mc_getData_data;
        }
    }
}