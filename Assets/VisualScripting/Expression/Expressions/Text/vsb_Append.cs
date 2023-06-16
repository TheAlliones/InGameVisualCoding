using System.Collections;
namespace VisualScripting
{
    public class vsb_Append : Expression
    {

        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            string t1 = Text.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            string t2 = Text.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Text(t1 + t2);
        }
    }
}