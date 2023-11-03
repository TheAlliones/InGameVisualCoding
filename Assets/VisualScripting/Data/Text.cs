using System;

namespace VisualScripting
{
    public class Text : Data
    {
        public static Text fromData(Data d)
        {
            if (d == null)
            {
                return defaultText();
            }
            try
            {
                return (Text)d;
            }
            catch (InvalidCastException)
            {
                return defaultText();
            }
        }
        public static Text defaultText()
        {
            return new Text();
        }

        private string m_value;

        public Text()
        {
            m_value = "";
        }
        public Text(string value)
        {
            m_value = value;
        }

        public void setValue(string value)
        {
            m_value = value;
        }

        public string getValue()
        {
            return m_value;
        }

        public override string toString()
        {
            return m_value;
        }
    }
}