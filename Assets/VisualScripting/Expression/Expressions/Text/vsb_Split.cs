using System.Collections;
namespace VisualScripting
{
    public class vsb_Split : Expression
    {

        protected override void execute()
        {
            m_evaluatedData = new Data[2];
            GetData(0);
            string t = Text.fromData(mc_getData_data).getValue();
            GetData(1);
            int i = (int) Number.fromData(mc_getData_data).getValue();
            m_evaluatedData[0] = new Text(t.Substring(0,i+1));
            m_evaluatedData[1] = new Text(t.Substring(i+1,t.Length-i-1));
        }
    }
}