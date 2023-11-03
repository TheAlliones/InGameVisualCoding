using System.Collections;

namespace VisualScripting
{
    public class vsb_OmniDirectionalWheels_Move : Expression
    {
        public vsb_OmniDirectionalWheels_Move()
        {
            m_executionticks = 1;
        }
        protected override void execute()
        {
            Data[] data = new Data[4];
            data[0] = GetData(0);
            data[1] = GetData(1);
            data[2] = GetData(2);
            data[3] = GetData(3);

            m_programm.m_programmExecuter.m_robot.m_cmanager.executeMethodInComponentM("OmniDirectionalWheels", "Move",data);
        }
    }
}