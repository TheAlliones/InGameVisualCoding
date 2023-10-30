using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_LevelFinished : Expression
    {

        protected override IEnumerator execute()
        {
            FailFinController.Instance.LevelFinished();
            LevelExecuter.Instance.StopLevel();
            yield return null;
        }
    }
}