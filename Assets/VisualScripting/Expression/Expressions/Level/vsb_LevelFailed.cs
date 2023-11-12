using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_LevelFailed : Expression
    {
        protected override void execute()
        {
            FailFinController.Instance.LevelFailed();
            LevelExecuter.Instance.StopLevel();
            
        }
    }
}