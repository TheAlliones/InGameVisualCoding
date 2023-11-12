using System.Collections;

namespace VisualScripting
{
    public class vsb_Equals : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            string d1 = mc_getData_data.toString();
            GetData(1);
            string d2 = mc_getData_data.toString();
            m_evaluatedData[0] = new Boolean((d1 == d2));
        }
    }
}