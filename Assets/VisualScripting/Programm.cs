using System.Collections.Generic;

namespace VisualScripting
{
    public class Programm
    {
        private Dictionary<string, Data> variables = new Dictionary<string, Data>();
        private List<Expression> expression = new List<Expression>();
        private Dictionary<string, int> functions = new Dictionary<string, int>();
        private Dictionary<string, bool> eventsWaited = new Dictionary<string, bool>();
        public ProgrammExecuter m_programmExecuter;
        private string m_event;

        public Programm()
        {

        }

        public void setExecutor(ProgrammExecuter executor)
        {
            m_programmExecuter = executor;
        }
        public bool addExpression(string name) {
            bool added = true;
            switch (name)
            {
                case "Divide":
                    expression.Add(new vsb_Divide());
                    break;
                case "GetFromVariable":
                    expression.Add(new vsb_GetFromVariable());
                    break;
                case "Plus":
                    expression.Add(new vsb_Plus());
                    break;
                case "Minus":
                    expression.Add(new vsb_Minus());
                    break;
                case "Multiply":
                    expression.Add(new vsb_Multiply());
                    break;
                case "Print":
                    expression.Add(new vsb_Print());
                    break;
                case "StoreToVariable":
                    expression.Add(new vsb_StoreToVariable());
                    break;
                case "Text":
                    expression.Add(new vsb_Text());
                    break;
                case "Number":
                    expression.Add(new vsb_Number());
                    break;
                case "Branch":
                    expression.Add(new vsb_Branch());
                    break;
                case "Equals":
                    expression.Add(new vsb_Equals());
                    break;
                case "Lesser":
                    expression.Add(new vsb_Lesser());
                    break;
                case "Greater":
                    expression.Add(new vsb_Greater());
                    break;
                case "Boolean":
                    expression.Add(new vsb_Boolean());
                    break;
                case "DataBranch":
                    expression.Add(new vsb_DataBranch());
                    break;
                case "While-Loop":
                    expression.Add(new vsb_While_Loop());
                    break;
                case "For-Loop":
                    expression.Add(new vsb_For_Loop());
                    break;
                case "Not":
                    expression.Add(new vsb_Not());
                    break;
                case "Modulo":
                    expression.Add(new vsb_Modulo());
                    break;
                case "Delay":
                    expression.Add(new vsb_Delay());
                    break;
                case "OmniDirectionalWheels_Move":
                    expression.Add(new vsb_OmniDirectionalWheels_Move());
                    break;
                default:
                    added = false;
                    break;
            }
            return added;
        }
        public int getAmount()
        {
            return expression.Count;
        }
        public void setupExpression(int index,string[] inputs, int[] following, Data[] addData)
        {
            expression[index].setup(this,inputs, following, addData);
        }
        public Expression getExpression(int index)
        {
            if(expression.Count > index)
            {
                return expression[index];
            }
            return null;
        }
        public Data getVariable(string id)
        {
            if (variables.ContainsKey(id))
            {
                return variables[id];
            }
            return null;
        }
        public void setVariable(string id, Data value) {
            if (variables.ContainsKey(id))
            {
                variables.Remove(id);
            }
            variables.Add(id, value);
        }
        public void addFunction(string name, int index)
        {
            functions.Add(name, index);
        }
        public void ExecuteFunction(string name)
        {
            if (functions.ContainsKey(name))
            {
                Utils.monoBehaviour.StartCoroutine(expression[functions[name]].Evaluate());
            }
        }
        public void ExecuteEvent(string name)
        {
            m_event = name;
            if (functions.ContainsKey(name))
            {
                if (eventsWaited.ContainsKey(name))
                {
                    eventsWaited.Remove(name);
                }
                eventsWaited.Add(name, false);
                Utils.monoBehaviour.StartCoroutine(expression[functions[name]].Evaluate());
            }
        }
        public bool isFunctionFinished(string name)
        {
            if (functions.ContainsKey(name))
            {
                return expression[functions[name]].m_finsihed;
            }
            return true;
        }
        public void setWaited()
        {
            eventsWaited.Remove(m_event);
            eventsWaited.Add(m_event, true);
        }
        public bool hasWaited()
        {
            if (m_event == null)
            {
                return false;
            }
            if (!eventsWaited.ContainsKey(m_event))
            {
                return false;
            }
            return eventsWaited[m_event];
        }
    }

}