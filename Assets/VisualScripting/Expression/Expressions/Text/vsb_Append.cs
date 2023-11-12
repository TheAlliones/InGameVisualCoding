using System.Collections;
namespace VisualScripting
{
    public class vsb_Append : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            string t1 = Text.fromData(mc_getData_data).getValue();
            GetData(1);
            string t2 = Text.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Text(t1 + t2);
        }
    }
}