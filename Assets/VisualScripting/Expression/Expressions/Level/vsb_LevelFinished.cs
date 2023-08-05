using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_LevelFinished : Expression
    {

        protected override IEnumerator evaluate()
        {
            Debug.Log("Level Finished!!!");
            yield return null;
        }
    }
}