using UnityEngine;
namespace VisualScripting
{
    public class vsb_DataBranch : Expression
    {
        private Data m_data;

        protected override void evaluate()
        {
            m_evaluatedData = new Data[3];
            if(m_data == null)
            {
                m_data = getData(0);
            }
            m_evaluatedData[0] = m_data;
            m_evaluatedData[1] = m_data;
            m_evaluatedData[2] = m_data;
        }
    }
}