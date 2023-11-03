using System.Collections;

namespace VisualScripting
{
    public class vsb_OnTarget : Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            m_evaluatedData[0] = new Boolean(Utils.world.onTarget(m_programm.m_programmExecuter.m_robot));
        }
    }
}