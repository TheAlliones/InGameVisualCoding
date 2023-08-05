using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VisualScripting
{
    public abstract class Expression
    {
        public bool m_finsihed;
        private Data[] mc_getEvaluatedData_data;

        protected Programm m_programm;
        private int[] m_following;
        private int[] m_inputs_exp;
        private int[] m_inputs_ind;

        protected Data[] m_evaluatedData;
        protected bool m_newevaluate = true;
        protected int m_executionticks = 0;
        protected Data mc_getData_data;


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

        public IEnumerator getEvaluatedData()
        {
            if (m_evaluatedData == null)
            {
                yield return Utils.monoBehaviour.StartCoroutine(evaluate());
            }
            else
            {
                if (m_newevaluate)
                {
                    yield return Utils.monoBehaviour.StartCoroutine(evaluate());
                }
            }
            if (m_evaluatedData == null)
            {
                Debug.Log("PROGRAMM FAILD TO EVALUATE");
            }
            mc_getEvaluatedData_data = m_evaluatedData;
        }

        public IEnumerator Evaluate()
        {
            m_finsihed = false;
            m_newevaluate = false;
            yield return Utils.monoBehaviour.StartCoroutine(evaluate());
            yield return Utils.monoBehaviour.StartCoroutine(EvaluateFollowing(0));
            m_finsihed = true;
        }

        public IEnumerator EvaluateFollowing(int index)
        {
            if (m_following.Length > index)
            {
                if(m_following[index] == -1)
                {
                    int lastTick = LevelExecuter.ACTIVE_TICK;
                    m_programm.m_isWaiting = true;
                    yield return new WaitUntil(() => LevelExecuter.WaitTicks(lastTick, m_executionticks));
                    m_programm.m_isWaiting = false;
                    if (m_executionticks > 0) m_programm.setWaited();
                }
                else
                {
                    int lastTick = LevelExecuter.ACTIVE_TICK;
                    m_programm.m_isWaiting = true;
                    yield return new WaitUntil(() => LevelExecuter.WaitTicks(lastTick, m_executionticks));
                    m_programm.m_isWaiting = false;
                    if (m_executionticks > 0) m_programm.setWaited();
                    yield return Utils.monoBehaviour.StartCoroutine(m_programm.getExpression(m_following[index]).Evaluate());
                }
            }
            else
            {
                int lastTick = LevelExecuter.ACTIVE_TICK;
                m_programm.m_isWaiting = true;
                yield return new WaitUntil(() => LevelExecuter.WaitTicks(lastTick, m_executionticks));
                m_programm.m_isWaiting = false;
                if (m_executionticks > 0) m_programm.setWaited();
            }
        }

        protected IEnumerator getData(int index)
        {
            mc_getData_data = null;
            if (m_inputs_exp[index] == -1)
            {
                yield return null;
            }
            else
            {
                Expression e = m_programm.getExpression(m_inputs_exp[index]);
                yield return Utils.monoBehaviour.StartCoroutine(e.getEvaluatedData());
                mc_getData_data = e.mc_getEvaluatedData_data[m_inputs_ind[index]];
            }
        }
        protected abstract IEnumerator evaluate();
        protected virtual void setupAddData(Data[] addData)
        {

        }
    }
}