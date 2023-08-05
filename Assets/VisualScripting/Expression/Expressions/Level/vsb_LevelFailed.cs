using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_LevelFailed : Expression
    {
        protected override IEnumerator evaluate()
        {
            Debug.Log("Level Failed!!!");
            yield return null;
        }
    }
}