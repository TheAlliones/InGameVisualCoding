using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_DataBranch : Expression
    {
        protected override void execute()
        {
            m_evaluatedData = new Data[3];
            Data d = GetData(0);
            m_evaluatedData[0] = d;
            m_evaluatedData[1] = d;
            m_evaluatedData[2] = d;
        }
    }
}