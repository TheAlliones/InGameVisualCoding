using System.Collections;

namespace VisualScripting
{
    public class vsb_LED_Toggel : Expression
    {
        public vsb_LED_Toggel()
        {
        }
        protected override IEnumerator execute()
        {
            yield return null;

            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("LED", "Toggel",null);
        }
    }
}