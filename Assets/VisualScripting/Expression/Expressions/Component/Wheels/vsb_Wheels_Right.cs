using System.Collections;

namespace VisualScripting
{
    public class vsb_Wheels_TurnRight : Expression
    {
        public vsb_Wheels_TurnRight()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator execute()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("Wheels", "TurnRight", null);
            yield return null;
        }
    }
}