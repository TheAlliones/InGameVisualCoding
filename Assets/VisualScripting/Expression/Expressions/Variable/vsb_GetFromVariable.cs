using System.Collections;

namespace VisualScripting
{
    public class vsb_GetFromVariable : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            m_evaluatedData[0] = m_programm.getVariable(Text.fromData(mc_getData_data).getValue());
        }
    }
}