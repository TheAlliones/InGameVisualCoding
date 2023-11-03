using System.Collections;

namespace VisualScripting
{
    public class vsb_LED_SetState : Expression
    {
        public vsb_LED_SetState()
        {
        }
        protected override void execute()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentS("LED", "SetState", GetData(0));
        }
    }
}