using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_ConsoleContains : Expression
    {
        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            string text = Text.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Boolean(Utils.console.ContainsText(text));
        }
    }
}