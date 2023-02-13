using System.Collections;

namespace VisualScripting
{
    public class vsb_Multiply : Expression
    {

        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            double n1 = Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            double n2 = Number.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Number(n1 * n2);
        }
    }
}