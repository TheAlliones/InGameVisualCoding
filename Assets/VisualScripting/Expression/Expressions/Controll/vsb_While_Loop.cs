using UnityEngine;
namespace VisualScripting
{
    public class vsb_While_Loop : Expression
    {
        public static int maxInterations = 1000;
        public vsb_While_Loop()
        {
            m_newevaluate = false;
        }

        protected override void evaluate()
        {
            int it = 0;
            m_evaluatedData = new Data[0];
            
            while(Boolean.fromData(getData(0)).getValue() && it < maxInterations)
            {
                EvaluateFollowing(1);
                it++;
            }
        }
    }
}