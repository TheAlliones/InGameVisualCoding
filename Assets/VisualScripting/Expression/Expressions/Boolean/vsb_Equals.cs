using System.Collections;

namespace VisualScripting
{
    public class vsb_Equals : Expression
    {

        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            string d1 = mc_getData_data.toString();
            yield return Utils.monoBehaviour.StartCoroutine(GetData(1));
            string d2 = mc_getData_data.toString();
            m_evaluatedData[0] = new Boolean((d1 == d2));
        }
    }
}