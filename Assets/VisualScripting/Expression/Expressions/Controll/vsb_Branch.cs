using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_Branch : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[0];
            GetData(0);
            bool b = Boolean.fromData(mc_getData_data).getValue();
            if (b)
            {
                ExecuteFollowing(1);
            }
            else
            {
                ExecuteFollowing(2);
            }
        }
    }
}