using System.Collections;

namespace VisualScripting
{
    public class vsb_Wheels_TurnLeft : Expression
    {
        public vsb_Wheels_TurnLeft()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator evaluate()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("Wheels", "TurnLeft", null);
            yield return null;
        }
    }
}