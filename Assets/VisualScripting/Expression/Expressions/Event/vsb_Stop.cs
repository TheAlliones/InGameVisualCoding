using System.Collections;

namespace VisualScripting
{
    public class vsb_Stop : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_programm.m_programmExecuter.Stop();
            yield return null;
        }
    }
}