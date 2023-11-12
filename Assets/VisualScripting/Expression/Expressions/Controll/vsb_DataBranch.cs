using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_DataBranch : Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[3];
            GetData(0);
            m_evaluatedData[0] = mc_getData_data;
            m_evaluatedData[1] = mc_getData_data;
            m_evaluatedData[2] = mc_getData_data;
        }
    }
}