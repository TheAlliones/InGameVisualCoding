using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_While_Loop : Expression
    {
        public static int maxInterations = 1000;

        protected override void execute()
        {
            int it = 0;
            m_evaluatedData = new Data[0];
            GetData(0);
            while (Boolean.fromData(mc_getData_data).getValue() && it < maxInterations)
            {
                ExecuteFollowing(1);
                it++;
                GetData(0);
            }
        }
    }
}