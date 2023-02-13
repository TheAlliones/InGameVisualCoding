using UnityEngine;
namespace VisualScripting
{
    public class vsb_Branch : Expression
    {

        protected override void evaluate()
        {
            m_evaluatedData = new Data[0];
            bool b = Boolean.fromData(getData(0)).getValue();
            
            if (b)
            {
                EvaluateFollowing(1);
            }
            else
            {
                EvaluateFollowing(2);
            }
        }
    }
}