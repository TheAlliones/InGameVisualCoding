using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VisualScripting
{
    public abstract class Expression
    {
        protected Programm m_programm;
        private int[] m_following;
        protected Data[] m_evaluatedData;
        private int[] m_inputs_exp;
        private int[] m_inputs_ind;
        protected bool m_newevaluate = true;
        protected int m_executionticks = 0;

        public void setup(Programm programm,string[] inputs, int[] following, Data[] addData)
        {
            m_programm = programm;
            m_inputs_exp = new int[inputs.Length];
            m_inputs_ind = new int[inputs.Length];
            for (int i = 0; i < inputs.Length; i++)
            {
                if(inputs[i] == "-1")
                {
                    m_inputs_exp[i] = -1;
                    m_inputs_ind[i] = -1;
                }
                else
                {
                    string[] i_s = inputs[i].Split("/");
                    m_inputs_exp[i] = int.Parse(i_s[0]);
                    m_inputs_ind[i] = int.Parse(i_s[1]);
                }
            }


            m_following = following;
            setupAddData(addData);
        }

        public Data[] getEvaluatedData()
        {
            if (m_evaluatedData == null)
            {
                evaluate();
            }
            else
            {
                if (m_newevaluate)
                {
                    evaluate();
                }
            }
            if (m_evaluatedData == null)
            {
                Debug.Log("PROGRAMM FAILD TO EVALUATE");
            }
            return m_evaluatedData;
        }

        public void Evaluate()
        {
            m_programm.modifyLeftToExecute(1);
            evaluate();
            EvaluateFollowing(0);
        }

        public void EvaluateFollowing(int index)
        {
            if (m_following.Length > index)
            {
                if(m_following[index] == -1)
                {
                    m_programm.modifyLeftToExecute(-1);
                    return;
                }
                if(m_executionticks > 0)
                {
                    MonoBehaviour monoBehaviour = GameObject.Find("Robots").GetComponent<RobotManager>();
                    monoBehaviour.StartCoroutine(EvaluateFollowingDelayed(index,m_executionticks));
                }
                else
                {
                    m_programm.getExpression(m_following[index]).Evaluate();
                    m_programm.modifyLeftToExecute(-1);
                }
            }
            else
            {
                m_programm.modifyLeftToExecute(-1);
            }
        }

        IEnumerator EvaluateFollowingDelayed(int index,int ticks)
        {
            yield return new WaitForSeconds(ProgrammExecuter.MsFromTicks(ticks));
            m_programm.modifyLeftToExecute(-1);
            m_programm.getExpression(m_following[index]).Evaluate();
        }
        protected Data getData(int index)
        {
            if(m_inputs_exp[index] == -1)
            {
                return null;
            }
            else
            {
                return m_programm.getExpression(m_inputs_exp[index]).getEvaluatedData()[m_inputs_ind[index]];
            }
        }
        
        protected abstract void evaluate();
        protected virtual void setupAddData(Data[] addData)
        {

        }
    }
}