using UnityEngine;

namespace VisualScripting
{
    public class vsb_Multiply : Expression
    {

        protected override void evaluate()
        {
            m_evaluatedData = new Data[1];
            double n1 = Number.fromData(getData(0)).getValue();
            double n2 = Number.fromData(getData(1)).getValue();
            m_evaluatedData[0] = new Number(n1 * n2);
        }
    }
}