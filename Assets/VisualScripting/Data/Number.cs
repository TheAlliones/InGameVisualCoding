namespace VisualScripting
{
    public class Number : Data
    {
        public static Number fromData(Data d) {
            if (d == null)
            {
                return defaultNumber();
            }
            return (Number)d;
        }
        public static Number defaultNumber()
        {
            return new Number();
        }

        private double m_value;

        public Number()
        {
            m_value = 0;
        }
        public Number(double value)
        {
            m_value = value;
        }

        public void setValue(double value) {
            m_value = value;
        }

        public double getValue() {
            return m_value;
        }
        public override string toString()
        {
            return ""+m_value;
        }
    }
}