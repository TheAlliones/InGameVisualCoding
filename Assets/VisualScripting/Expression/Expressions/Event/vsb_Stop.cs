using System.Collections;

namespace VisualScripting
{
    public class vsb_Stop : Expression
    {
        protected override void execute()
        {
            m_programm.m_programmExecuter.Stop();
            
        }
    }
}