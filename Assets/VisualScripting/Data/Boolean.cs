namespace VisualScripting
{
    public class Boolean : Data
    {
        public static Boolean fromData(Data d)
        {
            if(d == null)
            {
                return defaultBoolean();
            }
            return (Boolean)d;
        }
        public static Boolean defaultBoolean()
        {
            return new Boolean();
        }

        private bool m_value;

        public Boolean()
        {
            m_value = false;
        }
        public Boolean(bool value)
        {
            m_value = value;
        }

        public void setValue(bool value)
        {
            m_value = value;
        }

        public bool getValue()
        {
            return m_value;
        }
        public override string toString()
        {
            if (m_value)
            {
                return "true";
            }
            return "false";
        }
    }
}