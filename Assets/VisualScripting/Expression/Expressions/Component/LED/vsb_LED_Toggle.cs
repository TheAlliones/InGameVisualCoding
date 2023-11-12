using System.Collections;

namespace VisualScripting
{
    public class vsb_LED_Toggle : Expression
    {
        public vsb_LED_Toggle()
        {
        }
        protected override void execute()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("LED", "Toggle",null);
            
        }
    }
}