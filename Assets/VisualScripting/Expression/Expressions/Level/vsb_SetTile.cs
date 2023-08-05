using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_SetTile : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            bool forground = Boolean.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            int tileId = (int) Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(2));
            int x = (int) Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(3));
            int y = (int) Number.fromData(mc_getData_data).getValue();
            WorldLoader.Instance.SetTile(x, y, tileId, forground);
        }
    }
}