
using System.Collections;

namespace VisualScripting
{
    public class vsb_ColorSesor_IsMarked : Expression
    {
        public vsb_ColorSesor_IsMarked()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator execute()
        {
            yield return null;
            m_evaluatedData = m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentS("ColorSensor", "IsMarked", null);
        }
    }
}