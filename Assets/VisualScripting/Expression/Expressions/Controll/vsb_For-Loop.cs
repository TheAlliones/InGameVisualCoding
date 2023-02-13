using UnityEngine;
namespace VisualScripting
{
    public class vsb_For_Loop : Expression
    {
        public vsb_For_Loop()
        {
            m_newevaluate = false;
        }

        protected override void evaluate()
        {
            Debug.Log("Start:" + m_programm.m_programmExecuter.m_leftToExecute);
            m_evaluatedData = new Data[1];
            int from = (int) Number.fromData(getData(0)).getValue();
            int to = (int)Number.fromData(getData(1)).getValue();
            if(to > from)
            {
                for (int i = from; i < to; i++)
                {
                    m_evaluatedData[0] = new Number(i);
                    EvaluateFollowing(1);
                }
            }
            else if(from > to)
            {
                for (int i = from; i > to; i--)
                {
                    m_evaluatedData[0] = new Number(i);
                    EvaluateFollowing(1);
                }
            }
            Debug.Log("End:" + m_programm.m_programmExecuter.m_leftToExecute);
        }
    }
}