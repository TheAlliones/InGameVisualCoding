using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_SetTile : Expression
    {
        protected override IEnumerator execute()
        {
            m_evaluatedData = new Data[0];
            yield return Utils.monoBehaviour.StartCoroutine(GetData(0));
            bool forground = Boolean.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(GetData(1));
            int tileId = (int) Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(GetData(2));
            int x = (int) Number.fromData(mc_getData_data).getValue();
            yield return Utils.monoBehaviour.StartCoroutine(GetData(3));
            int y = (int) Number.fromData(mc_getData_data).getValue();
            WorldLoader.Instance.SetTile(x, y, tileId, forground);
        }
    }
}