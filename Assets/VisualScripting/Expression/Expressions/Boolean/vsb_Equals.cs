using System.Collections;

namespace VisualScripting
{
    public class vsb_Equals : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            string d1 = GetData(0).toString();
            string d2 = GetData(1).toString();
            m_evaluatedData[0] = new Boolean((d1 == d2));
        }
    }
}