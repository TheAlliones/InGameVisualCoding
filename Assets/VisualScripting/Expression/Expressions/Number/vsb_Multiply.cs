using System.Collections;

namespace VisualScripting
{
    public class vsb_Multiply : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            double n1 = Number.fromData(mc_getData_data).getValue();
            GetData(1);
            double n2 = Number.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Number(n1 * n2);
        }
    }
}