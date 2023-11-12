using System.Collections;

namespace VisualScripting
{
    public class vsb_GetFromVariable : Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            m_evaluatedData[0] = m_programm.getVariable(Text.fromData(mc_getData_data).getValue());
        }
    }
}