using System.Collections;

namespace VisualScripting
{
    public class vsb_And : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            bool b1 = Boolean.fromData(mc_getData_data).getValue();
            GetData(1);
            bool b2 = Boolean.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Boolean(b2 && b1);
        }
    }
}