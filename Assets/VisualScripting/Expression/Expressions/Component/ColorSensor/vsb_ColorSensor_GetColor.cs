
using System.Collections;

namespace VisualScripting
{
    public class vsb_ColorSesor_GetColor : Expression
    {
        public vsb_ColorSesor_GetColor()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator execute()
        {
            yield return null;
            m_evaluatedData = m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentS("ColorSensor", "GetColor", null);
        }
    }
}