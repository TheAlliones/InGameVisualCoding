using System.Collections.Generic;
using UnityEngine;

namespace VisualScripting
{
    public class Programm
    {
        private Dictionary<string, Data> m_variables = new Dictionary<string, Data>();
        private List<Expression> m_expression = new List<Expression>();
        private Dictionary<string, int> m_events = new Dictionary<string, int>();
        private Dictionary<string, bool> m_eventsWaited = new Dictionary<string, bool>();
        public ProgrammExecuter m_programmExecuter;
        private string m_event;
        public bool m_isWaiting;

        public bool addExpression(string name) {
            bool added = true;
            switch (name)
            {
                case "Divide":
                    m_expression.Add(new vsb_Divide());
                    break;
                case "GetFromVariable":
                    m_expression.Add(new vsb_GetFromVariable());
                    break;
                case "Plus":
                    m_expression.Add(new vsb_Plus());
                    break;
                case "Minus":
                    m_expression.Add(new vsb_Minus());
                    break;
                case "Multiply":
                    m_expression.Add(new vsb_Multiply());
                    break;
                case "Print":
                    m_expression.Add(new vsb_Print());
                    break;
                case "StoreToVariable":
                    m_expression.Add(new vsb_StoreToVariable());
                    break;
                case "Text":
                    m_expression.Add(new vsb_Text());
                    break;
                case "Number":
                    m_expression.Add(new vsb_Number());
                    break;
                case "Branch":
                    m_expression.Add(new vsb_Branch());
                    break;
                case "Equals":
                    m_expression.Add(new vsb_Equals());
                    break;
                case "Lesser":
                    m_expression.Add(new vsb_Lesser());
                    break;
                case "Greater":
                    m_expression.Add(new vsb_Greater());
                    break;
                case "Boolean":
                    m_expression.Add(new vsb_Boolean());
                    break;
                case "DataBranch":
                    m_expression.Add(new vsb_DataBranch());
                    break;
                case "While-Loop":
                    m_expression.Add(new vsb_While_Loop());
                    break;
                case "For-Loop":
                    m_expression.Add(new vsb_For_Loop());
                    break;
                case "Not":
                    m_expression.Add(new vsb_Not());
                    break;
                case "Modulo":
                    m_expression.Add(new vsb_Modulo());
                    break;
                case "Delay":
                    m_expression.Add(new vsb_Delay());
                    break;
                case "OmniDirectionalWheels_Move":
                    m_expression.Add(new vsb_OmniDirectionalWheels_Move());
                    break;
                case "Wheels_Forward":
                    m_expression.Add(new vsb_Wheels_Forward());
                    break;
                case "Wheels_Backward":
                    m_expression.Add(new vsb_Wheels_Backward());
                    break;
                case "Wheels_TurnLeft":
                    m_expression.Add(new vsb_Wheels_TurnLeft());
                    break;
                case "Wheels_TurnRight":
                    m_expression.Add(new vsb_Wheels_TurnRight());
                    break;
                case "Direction":
                    m_expression.Add(new vsb_Direction());
                    break;
                case "UltraSonicSensor_GetDistance":
                    m_expression.Add(new vsb_UltraSonicSensor_GetDistance());
                    break;
                case "And":
                    m_expression.Add(new vsb_And());
                    break;
                case "Or":
                    m_expression.Add(new vsb_Or());
                    break;
                case "Stop":
                    m_expression.Add(new vsb_Stop());
                    break;
                case "OnTarget":
                    m_expression.Add(new vsb_OnTarget());
                    break;
                case "Append":
                    m_expression.Add(new vsb_Append());
                    break;
                case "Split":
                    m_expression.Add(new vsb_Split());
                    break;
                case "Marker_Mark":
                    m_expression.Add(new vsb_Marker_Mark());
                    break;
                case "LevelFailed":
                    m_expression.Add(new vsb_LevelFailed());
                    break;
                case "LevelFinished":
                    m_expression.Add(new vsb_LevelFinished());
                    break;
                case "RobotOnTarget":
                    m_expression.Add(new vsb_RobotOnTarget());
                    break;
                case "RobotPosition":
                    m_expression.Add(new vsb_RobotPosition());
                    break;
                case "SetTile":
                    m_expression.Add(new vsb_SetTile());
                    break;
                case "GetTile":
                    m_expression.Add(new vsb_GetTile());
                    break;
                case "RandomNumber":
                    m_expression.Add(new vsb_RandomNumber());
                    break;
                case "Get":
                    m_expression.Add(new vsb_Get());
                    break;
                case "Set":
                    m_expression.Add(new vsb_Set());
                    break;
                case "LED_SetState":
                    m_expression.Add(new vsb_LED_SetState());
                    break;
                case "LED_Toggle":
                    m_expression.Add(new vsb_LED_Toggle());
                    break;
                case "ColorSensor_GetColor":
                    m_expression.Add(new vsb_ColorSesor_GetColor());
                    break;
                case "ColorSensor_IsMarked":
                    m_expression.Add(new vsb_ColorSesor_IsMarked());
                    break;
                case "ConsoleContains":
                    m_expression.Add(new vsb_ConsoleContains());
                    break;
                case "ComponentActivated":
                    m_expression.Add(new vsb_ComponentActivated());
                    break;
                default:
                    added = false;
                    break;
            }
            return added;
        }
        public void setExecutor(ProgrammExecuter executor)
        {
            m_programmExecuter = executor;
        }
        public int getAmount()
        {
            return m_expression.Count;
        }
        public void setupExpression(int index,string[] inputs, int[] following, Data[] addData)
        {
            if(index >= m_expression.Count)
            {
                Utils.console.Log(m_programmExecuter.m_robot.name, "Failed load Programm!");
            }
            else
            {
                m_expression[index].setup(this, inputs, following, addData);
            }
        }
        public Expression getExpression(int index)
        {
            if(m_expression.Count > index)
            {
                return m_expression[index];
            }
            return null;
        }
        public Data getVariable(string id)
        {
            if (m_variables.ContainsKey(id))
            {
                return m_variables[id];
            }
            return null;
        }
        public void setVariable(string id, Data value) {
            if (m_variables.ContainsKey(id))
            {
                m_variables.Remove(id);
            }
            m_variables.Add(id, value);
        }
        public void addEvent(string name, int index)
        {
            m_events.Add(name, index);
        }
        public void ExecuteEvent(string name)
        {
            m_event = name;
            if (m_events.ContainsKey(name))
            {
                if (m_eventsWaited.ContainsKey(name))
                {
                    m_eventsWaited.Remove(name);
                }
                m_eventsWaited.Add(name, false);
                Utils.monoBehaviour.StartCoroutine(m_expression[m_events[name]].Execute());
            }
        }
        public bool isEventFinished(string name)
        {
            if (m_events.ContainsKey(name))
            {
                return m_expression[m_events[name]].m_finsihed;
            }
            return true;
        }
        public bool ExistsEvent(string name)
        {
            return m_events.ContainsKey(name);
        }
        public void setWaited()
        {
            m_eventsWaited.Remove(m_event);
            m_eventsWaited.Add(m_event, true);
        }
        public bool hasWaited()
        {
            if (m_event == null)
            {
                return false;
            }
            if (!m_eventsWaited.ContainsKey(m_event))
            {
                return false;
            }
            return m_eventsWaited[m_event];
        }
        public void reset()
        {
            m_variables = new Dictionary<string, Data>();
            m_isWaiting = false;
        }
    }
}