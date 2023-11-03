using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_Delay : Expression
    {
        protected override void execute()
        {
            m_executionticks = (int) Number.fromData(GetData(0)).getValue();
            m_evaluatedData = new Data[0];
        }
    }
}