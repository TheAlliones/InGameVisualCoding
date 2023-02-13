namespace VisualScripting
{
    public class vsb_GetFromVariable : Expression
    {
        protected override void evaluate()
        {
            m_evaluatedData = new Data[1];
            m_evaluatedData[0] = m_programm.getVariable(Text.fromData(getData(0)).getValue());
        }
    }
}