using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_GetTile : Expression
    {
        protected override IEnumerator evaluate()
        {
            m_evaluatedData = new Data[1];
            yield return Utils.monoBehaviour.StartCoroutine(getData(0));
            bool forground = Boolean.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(1));
            int x = (int)Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(getData(2));
            int y = (int)Number.fromData(mc_getData_data).getValue();
            int id = WorldLoader.Instance.GetTileId(x, y, forground);
            m_evaluatedData[0] = new Number(id);
        }
    }
}