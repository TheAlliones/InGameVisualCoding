using System.Collections;

namespace VisualScripting
{
    public class vsb_Greater : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            double n1 = Number.fromData(GetData(0)).getValue();
            double n2 = Number.fromData(GetData(1)).getValue();
            m_evaluatedData[0] = new Boolean(n1 > n2);
        }
    }
}