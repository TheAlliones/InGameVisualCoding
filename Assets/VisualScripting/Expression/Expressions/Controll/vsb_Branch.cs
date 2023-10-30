using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_Branch : Expression
    {

        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            bool b = Boolean.fromData(mc_getData_data).getValue();
            if (b)
            {
                yield return Utils.monoBehaviour.StartCoroutine(ExecuteFollowing(1));
            }
            else
            {
                yield return Utils.monoBehaviour.StartCoroutine(ExecuteFollowing(2));
            }
        }
    }
}