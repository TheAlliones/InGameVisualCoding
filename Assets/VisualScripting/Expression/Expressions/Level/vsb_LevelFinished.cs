using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_LevelFinished : Expression
    {

        protected override void execute()
        {
            FailFinController.Instance.LevelFinished();
            LevelExecuter.Instance.m_stopNextUpdate = true;
        }
    }
}