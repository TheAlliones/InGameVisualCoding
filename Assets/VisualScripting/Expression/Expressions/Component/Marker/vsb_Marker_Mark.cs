using System.Collections;

namespace VisualScripting
{
    public class vsb_Marker_Mark : Expression
    {
        public vsb_Marker_Mark()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator execute()
        {
            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("Marker", "Mark", null);
            yield return null;
        }
    }
}