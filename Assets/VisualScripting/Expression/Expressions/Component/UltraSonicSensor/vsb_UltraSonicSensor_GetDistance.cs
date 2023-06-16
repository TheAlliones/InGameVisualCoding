using System.Collections;

namespace VisualScripting
{
    public class vsb_UltraSonicSensor_GetDistance : Expression
    {
        public vsb_UltraSonicSensor_GetDistance()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator evaluate()
        {
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            m_evaluatedData = m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentS("UltraSonicSensor", "GetDistance", mc_getData_data);
            yield return null;
        }
    }
}