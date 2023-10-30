using System.Collections;

namespace VisualScripting
{
    public class vsb_Direction : Expression
    {
        Number m_number;

        protected override void setupAddData(Data[] addData)
        {
            m_number = Number.fromData(addData[0]);
        }

        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[1];
            m_evaluatedData[0] = m_number;
            yield return null;
        }
    }
}