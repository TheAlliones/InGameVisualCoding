using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_While_Loop : Expression
    {
        public static int maxInterations = 1000;
        public vsb_While_Loop()
        {
            m_newevaluate = false;
        }

        protected override IEnumerator evaluate()
        {
            int it = 0;
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            while (Boolean.fromData(mc_getData_data).getValue() && it < maxInterations)
            {
                yield return Utils.monoBehaviour.StartCoroutine(EvaluateFollowing(1));
                it++;
                yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            }
        }
    }
}