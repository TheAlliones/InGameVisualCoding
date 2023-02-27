using System.Collections;

namespace VisualScripting
{
    public class vsb_Stop : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_programm.m_programmExecuter.m_robot.StopProgramm();
            yield return null;
        }
    }
}