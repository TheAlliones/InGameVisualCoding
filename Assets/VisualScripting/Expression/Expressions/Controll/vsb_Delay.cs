using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_Delay : Expression
    {
        protected override IEnumerator evaluate()
        {
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            m_executionticks = (int) Number.fromData(mc_getData_data).getValue();
            m_evaluatedData = new Data[0];
        }
    }
}