using System.Collections;

namespace VisualScripting
{
    public class vsb_Text : Expression
    {
        Text m_text;

        protected override void setupAddData(Data[] addData)
        {
            m_text = Text.fromData(addData[0]);
        }


        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            m_evaluatedData[0] = m_text;
            yield return null;
        }
    }
}