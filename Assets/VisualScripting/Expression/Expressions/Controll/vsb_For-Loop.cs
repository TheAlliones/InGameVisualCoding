using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_For_Loop : Expression
    {
        public vsb_For_Loop() 
        {
            m_newEvaluating = false;
        }

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            int from = (int) Number.fromData(GetData(0)).getValue();
            int to = (int)Number.fromData(GetData(1)).getValue();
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