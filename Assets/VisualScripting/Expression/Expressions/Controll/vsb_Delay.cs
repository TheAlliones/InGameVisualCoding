using UnityEngine;
namespace VisualScripting
{
    public class vsb_Delay : Expression
    {
        protected override void evaluate()
        {
            m_executionticks = (int) Number.fromData(getData(0)).getValue();
            m_evaluatedData = new Data[0];
        }
    }
}