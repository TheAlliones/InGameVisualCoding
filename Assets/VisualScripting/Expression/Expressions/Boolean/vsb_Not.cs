using System.Collections;

namespace VisualScripting
{
    public class vsb_Not : Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            bool b = Boolean.fromData(GetData(0)).getValue();
            m_evaluatedData[0] = new Boolean(!b);
        }
    }
}