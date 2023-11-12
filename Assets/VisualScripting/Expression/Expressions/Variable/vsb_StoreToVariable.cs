using System.Collections;

namespace VisualScripting
{
    public class vsb_StoreToVariable: Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[0];
            GetData(0);
            string name = Text.fromData(mc_getData_data).getValue();
            GetData(1);
            m_programm.setVariable(name, mc_getData_data);
        }
    }
}