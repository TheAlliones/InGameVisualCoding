using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_SetTile : Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[0];
            GetData(0);
            bool forground = Boolean.fromData(mc_getData_data).getValue();
            GetData(1);
            int tileId = (int) Number.fromData(mc_getData_data).getValue();
            GetData(2);
            int x = (int) Number.fromData(mc_getData_data).getValue();
            GetData(3);
            int y = (int) Number.fromData(mc_getData_data).getValue();
            WorldLoader.Instance.SetTile(x, y, tileId, forground);
        }
    }
}