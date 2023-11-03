using System.Collections;

namespace VisualScripting
{
    public class vsb_Set : Expression
    {
        Text m_variableName;

        protected override void setupAddData(Data[] addData)
        {
            m_variableName = Text.fromData(addData[0]);
        }
        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            m_programm.setVariable(m_variableName.getValue(), mc_getData_data);
        }
    }
}