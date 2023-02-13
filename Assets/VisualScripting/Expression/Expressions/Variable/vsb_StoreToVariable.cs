using System.Collections;

namespace VisualScripting
{
    public class vsb_StoreToVariable: Expression
    {
        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            string name = Text.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            m_programm.setVariable(name, mc_getData_data);
        }
    }
}