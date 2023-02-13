namespace VisualScripting
{
    public class vsb_StoreToVariable: Expression
    {
        protected override void evaluate()
        {
            m_evaluatedData = new Data[0];
            m_programm.setVariable(Text.fromData(getData(0)).getValue(), getData(1));
        }
    }
}