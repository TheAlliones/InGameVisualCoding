using System.Collections;

namespace VisualScripting
{
    public class vsb_And : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            bool b1 = Boolean.fromData(GetData(0)).getValue();
            bool b2 = Boolean.fromData(GetData(1)).getValue();
            m_evaluatedData[0] = new Boolean(b2 && b1);
        }
    }
}