using System.Collections;

namespace VisualScripting
{
    public class vsb_LED_SetState : Expression
    {
        public vsb_LED_SetState()
        {
        }
        protected override IEnumerator execute()
        {
            Data[] data = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            data[0] = mc_getData_data;

            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("LED", "SetState", data);
        }
    }
}