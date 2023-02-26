using System.Collections;

namespace VisualScripting
{
    public class vsb_Wheels_Forward : Expression
    {
        public vsb_Wheels_Forward()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator evaluate()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("Wheels", "Forward", null);
            yield return null;
        }
    }
}