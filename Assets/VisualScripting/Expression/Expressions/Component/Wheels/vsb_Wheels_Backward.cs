using System.Collections;

namespace VisualScripting
{
    public class vsb_Wheels_Backward : Expression
    {
        public vsb_Wheels_Backward()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator evaluate()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentS("Wheels", "Backward", null);
            yield return null;
        }
    }
}