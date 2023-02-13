using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_For_Loop : Expression
    {
        public vsb_For_Loop()
        {
            m_newevaluate = false;
        }

        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            int from = (int) Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            int to = (int)Number.fromData(mc_getData_data).getValue();
            if(to > from)
            {
                for (int i = from; i < to; i++)
                {
                    m_evaluatedData[0] = new Number(i);
                    yield return Utils.monoBehaviour.StartCoroutine(EvaluateFollowing(1));
                }
            }
            else if(from > to)
            {
                for (int i = from; i > to; i--)
                {
                    m_evaluatedData[0] = new Number(i);
                    yield return Utils.monoBehaviour.StartCoroutine(EvaluateFollowing(1));
                }
            }
        }
    }
}