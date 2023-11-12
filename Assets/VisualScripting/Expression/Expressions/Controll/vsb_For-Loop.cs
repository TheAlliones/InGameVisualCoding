using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_For_Loop : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            int from = (int) Number.fromData(mc_getData_data).getValue();
            GetData(1);
            int to = (int)Number.fromData(mc_getData_data).getValue();
            if(to > from)
            {
                for (int i = from; i < to; i++)
                {
                    m_evaluatedData[0] = new Number(i);
                    ExecuteFollowing(1);
                }
            }
            else if(from > to)
            {
                for (int i = from; i > to; i--)
                {
                    m_evaluatedData[0] = new Number(i);
                    ExecuteFollowing(1);
                }
            }
        }
    }
}