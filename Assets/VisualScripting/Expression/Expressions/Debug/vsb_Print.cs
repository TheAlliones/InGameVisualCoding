using UnityEngine;

namespace VisualScripting
{
    public class vsb_Print : Expression
    {

        protected override void evaluate()
        {
            m_evaluatedData = new Data[0];
            if(getData(0) == null)
            {
               Utils.console.Log("Programm","");
            }
            else
            {
                Utils.console.Log("Programm",getData(0).toString());
            }
        }
    }
}