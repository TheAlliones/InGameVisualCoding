using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_LevelFailed : Expression
    {
        protected override IEnumerator evaluate()
        {
            FailFinController.Instance.LevelFailed();
            LevelExecuter.Instance.StopLevel();
            yield return null;
        }
    }
}