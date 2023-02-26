using System.Collections;

namespace VisualScripting
{
    public class vsb_OmniDirectionalWheels_Move : Expression
    {
        public vsb_OmniDirectionalWheels_Move()
        {
            m_executionticks = 1;
        }
        protected override IEnumerator evaluate()
        {
            Data[] data = new Data[4];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            data[0] = mc_getData_data;
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            data[1] = mc_getData_data;
            yield return Utils.monoBehaviour.StartCoroutine(getData(2));
            data[2] = mc_getData_data;
            yield return Utils.monoBehaviour.StartCoroutine(getData(3));
            data[3] = mc_getData_data;

            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("OmniDirectionalWheels", "Move",data);
            yield return null;
        }
    }
}