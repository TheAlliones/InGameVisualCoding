using System.Collections;

namespace VisualScripting
{
    public class vsb_Boolean : Expression
    {
        Boolean m_bool;

        protected override void setupAddData(Data[] addData)
        {
            m_bool = Boolean.fromData(addData[0]);
        }


        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            m_evaluatedData[0] = m_bool;
            yield return null;
        }
    }
}