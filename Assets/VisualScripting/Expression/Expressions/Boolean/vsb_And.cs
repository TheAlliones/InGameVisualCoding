using System.Collections;

namespace VisualScripting
{
    public class vsb_And : Expression
    {

        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            bool b1 = Boolean.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            bool b2 = Boolean.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Boolean(b2 && b1);
        }
    }
}