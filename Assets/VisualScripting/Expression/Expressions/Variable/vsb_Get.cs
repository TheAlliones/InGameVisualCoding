using System.Collections;

namespace VisualScripting
{
    public class vsb_Get : Expression
    {
        Text m_variableName;

        protected override void setupAddData(Data[] addData)
        {
            m_variableName = Text.fromData(addData[0]);
        }
        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[1];
            m_evaluatedData[0] = m_programm.getVariable(m_variableName.getValue());
            yield return null;
        }
    }
}