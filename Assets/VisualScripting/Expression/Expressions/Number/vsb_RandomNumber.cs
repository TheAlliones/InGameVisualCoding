using System.Collections;
using Unity.Mathematics;

namespace VisualScripting
{
    public class vsb_RandomNumber : Expression
    {
        Random random;
        public vsb_RandomNumber()
        {
            random = new Random();
            random.InitState(3274837482);
        }

        protected override void execute()
        {
            m_evaluatedData = new Data[1];
            GetData(0);
            double n1 = Number.fromData(mc_getData_data).getValue();
            GetData(1);
            double n2 = Number.fromData(mc_getData_data).getValue();

            m_evaluatedData[0] = new Number(random.NextDouble(n1,n2));
        }
    }
}