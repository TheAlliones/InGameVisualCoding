using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VisualScripting
{
    public abstract class Expression
    {
        public bool m_finsihed;

        protected Programm m_programm;
        private int[] m_following;
        private int[] m_inputs_exp;
        private int[] m_inputs_ind;

        protected Data[] m_evaluatedData;
        protected int m_executionticks = 0;
        protected bool m_newEvaluating = true;
        protected bool m_delayedExecute = false;


        public void setup(Programm programm,string[] inputs, int[] following, Data[] addData)
        {
            m_programm = programm;
            m_inputs_exp = new int[inputs.Length];
            m_inputs_ind = new int[inputs.Length];
            for (int i = 0; i < inputs.Length; i++)
            {
                if (inputs[i] == "-1")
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

        public void Execute()
        {
            m_finsihed = false;
            if (m_delayedExecute)
            {
                Utils.monoBehaviour.StartCoroutine(executeDelayed());
            }
            else
            {
                execute();
                ExecuteFollowing(0);
            }
        }

        public void ExecuteFollowing(int index)
        {
            if(m_executionticks > 0 && index == 0)
            {
                Utils.monoBehaviour.StartCoroutine(ExecuteFollowingDelay(index, true));
            }
            else
            {
                ExecuteFollowingNoDelay(index);
                m_finsihed = true;
            }
        }
        public void ExecuteFollowingNoDelay(int index)
        {
            if (m_following.Length > index)
            {
                if (m_following[index] != -1)
                {
                    m_programm.getExpression(m_following[index]).Execute();
                }
            }
        }
        public IEnumerator ExecuteFollowingDelay(int index, bool setFinished)
        {
            int lastTick = LevelExecuter.ACTIVE_TICK;
            m_programm.m_isWaiting = true;
            yield return new WaitUntil(() => LevelExecuter.WaitTicks(lastTick, m_executionticks));
            m_programm.m_isWaiting = false;
            m_programm.setWaited();
            if (m_following.Length > index && m_following[index] != -1)
            {
                m_programm.getExpression(m_following[index]).Execute();
            }
            if (setFinished)
            {
                m_finsihed = true;
            }
        }

        public Data[] GetExecutedData()
        {
            if (m_evaluatedData == null)
            {
                if (m_executionticks == 0)
                {
                    execute();
                }
            }
            else
            {
                if (m_newEvaluating)
                {
                    if (m_executionticks == 0)
                    {
                        execute();
                    }
                }
            }
            if (m_evaluatedData == null)
            {
                Utils.console.Log(m_programm.m_programmExecuter.m_robot.m_name, "Daten konnten nicht gefunden werden!");
            }
            return m_evaluatedData;
        }
        protected Data GetData(int index)
        {
            if (m_inputs_exp.Length > index && m_inputs_exp[index] != -1)
            {
                Expression e = m_programm.getExpression(m_inputs_exp[index]);
                Data[] executedData = e.GetExecutedData();
                if (e.mc_getEvaluatedData_data != null)
                {
                    return executedData[m_inputs_ind[index]];
                }
            }
            return null;
        }
        protected virtual void execute() { }
        protected virtual IEnumerator executeDelayed() { yield return null; }
        protected virtual void setupAddData(Data[] addData) { }

    }
}